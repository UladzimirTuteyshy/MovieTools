using MovieTools.Core.Collections;
using MovieTools.Core.Files;
using MovieTools.Core.Posters;

namespace MovieTools.Core.Unsorted;

public static class UnsortedPlanner
{
    public static UnsortedPlan Plan(
        IReadOnlyList<UnsortedRequest> requests, IReadOnlyDictionary<string, CollectionState> states)
    {
        var drafts = requests.Select(request => new Draft(request)).ToList();
        var moves = new List<CollectionMove>();

        foreach (var group in drafts.GroupBy(draft => draft.Request.Source))
        {
            var source = group.Key;
            var list = group.ToList();

            if (!states.TryGetValue(source.Name, out var state))
            {
                list.ForEach(draft => draft.Fail("The folder could not be read."));
                continue;
            }

            CheckIds(list, state);

            if (source.Naming.Numbered)
                NumberPosters(list, state, source, moves);
            else
                NameByIdOnly(list, source, moves);

            CheckTargets(list, state, source, moves);
        }

        var plan = new UnsortedPlan([.. drafts.Select(draft => draft.ToItem())], moves);
        return plan.IsValid ? plan : plan with { Moves = [] };
    }

    private static void CheckIds(List<Draft> drafts, CollectionState state)
    {
        foreach (var draft in drafts)
        {
            var request = draft.Request;
            draft.Parsed = request.Source.Naming.Split(request.FileName);

            if (request.Id.Length == 0 || request.Id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                draft.Fail("Choose an id from the list.");
            else if (draft.Parsed is null)
                draft.Fail($"This is not a {request.Source.Naming.Extension} file.");
            else if (!state.KnownIds.TryGetValue(request.Id, out var canonical))
                draft.Fail("This id is not in the movie log.");
            else
            {
                draft.Id = canonical;
                if (state.UsedIds.Contains(canonical))
                    draft.Fail("A file with this id already exists.");
            }
        }

        var repeated = drafts.Where(draft => draft.IsOk)
            .GroupBy(draft => draft.Id, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .ToList();

        foreach (var draft in repeated.SelectMany(group => group))
            draft.Fail("The same id is chosen for another file.");
    }

    private static void NameByIdOnly(List<Draft> drafts, CollectionSource source, List<CollectionMove> moves)
    {
        foreach (var draft in drafts.Where(draft => draft.IsOk).ToList())
        {
            if (draft.Request.Number is not null)
            {
                draft.Fail("Numbers are only used for posters.");
                continue;
            }

            draft.NewName = draft.Id + draft.Parsed!.Extension;
            moves.Add(MoveOf(draft, source));
        }
    }

    private static void NumberPosters(
        List<Draft> drafts, CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        var valid = drafts.Where(draft => draft.IsOk).ToList();

        foreach (var keeper in valid.Where(draft => IsKeeper(draft, source)).Where(draft => draft.Request.Number is not null))
            keeper.Fail("This poster already has a number.");

        var keepers = valid.Where(draft => draft.IsOk && IsKeeper(draft, source)).ToList();
        var fresh = valid.Where(draft => draft.IsOk && !IsKeeper(draft, source)).ToList();

        if (fresh.Any(draft => draft.Request.Number is not null))
            InsertPosters(drafts, keepers, fresh, state, source, moves);
        else
            AppendPosters(keepers, fresh, state, source, moves);
    }

    private static void AppendPosters(
        List<Draft> keepers, List<Draft> fresh, CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        foreach (var keeper in keepers)
        {
            keeper.PosterNumber = NumberOf(keeper.Parsed!);
            keeper.NewName = keeper.Parsed!.Prefix + keeper.Id + keeper.Parsed.Extension;
            moves.Add(MoveOf(keeper, source));
        }

        int next = state.NextNumber;
        foreach (var draft in fresh)
        {
            draft.PosterNumber = next;
            draft.NewName = new PosterFile(next++, draft.Id + draft.Parsed!.Extension).FileName;
            moves.Add(MoveOf(draft, source));
        }
    }

    private static void InsertPosters(
        List<Draft> all, List<Draft> keepers, List<Draft> fresh,
        CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        var typed = fresh.Where(draft => draft.Request.Number is not null).ToList();

        if (BlockReason(all, state, source) is { } reason)
        {
            typed.ForEach(draft => draft.Fail(reason));
            return;
        }

        int total = state.NumberedPosters.Count + fresh.Count;
        foreach (var draft in typed.Where(draft => draft.Request.Number is < 1 || draft.Request.Number > total))
            draft.Fail($"Number must be from 1 to {total}.");

        var twice = typed.Where(draft => draft.IsOk)
            .GroupBy(draft => draft.Request.Number)
            .Where(group => group.Count() > 1)
            .ToList();

        foreach (var group in twice)
            foreach (var draft in group)
                draft.Fail($"Number {group.Key} is chosen twice.");

        if (typed.Exists(draft => !draft.IsOk)) return;

        var slots = new Slot?[total];
        foreach (var draft in typed)
            slots[draft.Request.Number!.Value - 1] = new Slot(null, draft);

        var queue = new Queue<Slot>(
            state.NumberedPosters.OrderBy(poster => poster.Number)
                .Select(poster => new Slot(poster, keepers.FirstOrDefault(keeper => IsFileOf(keeper, poster))))
                .Concat(fresh.Where(draft => draft.Request.Number is null).Select(draft => new Slot(null, draft))));

        for (int i = 0; i < slots.Length; i++)
            slots[i] ??= queue.Dequeue();

        for (int i = 0; i < slots.Length; i++)
            Place(slots[i]!, i + 1, source, moves);
    }

    private static string? BlockReason(List<Draft> all, CollectionState state, CollectionSource source)
    {
        if (state.HasDuplicateNumbers)
            return "The folder has repeated poster numbers: renumber it with the wand on the Posters tab first.";

        if (state.HasDuplicateTails)
            return "Two posters in the folder have the same id: fix that first.";

        var assigned = all.Where(draft => UnsortedService.IsInFolder(source.Folder, draft.Request.FullPath))
            .Select(draft => draft.Request.FileName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return state.UnnumberedPosters.Any(name => !assigned.Contains(name))
            ? "Some posters in the folder have no number: renumber it with the wand on the Posters tab first."
            : null;
    }

    private static void Place(Slot slot, int number, CollectionSource source, List<CollectionMove> moves)
    {
        string tail = slot.Draft is { } owner ? owner.Id + owner.Parsed!.Extension : slot.Existing!.Tail;
        string newName = new PosterFile(number, tail).FileName;

        if (slot.Draft is { } placed)
        {
            placed.PosterNumber = number;
            placed.NewName = newName;
            moves.Add(MoveOf(placed, source));
        }
        else if (!string.Equals(slot.Existing!.FileName, newName, StringComparison.Ordinal))
        {
            moves.Add(new CollectionMove(source, new FileMove(
                Path.Combine(source.Folder, slot.Existing.FileName), Path.Combine(source.Folder, newName))));
        }
    }

    private static void CheckTargets(
        List<Draft> drafts, CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        var vacated = moves
            .Where(move => move.Source == source && UnsortedService.IsInFolder(source.Folder, move.Move.From))
            .Select(move => Path.GetFileName(move.Move.From))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var taken = drafts
            .Where(draft => draft.IsOk && state.FileNames.Contains(draft.NewName) && !vacated.Contains(draft.NewName))
            .ToList();

        foreach (var draft in taken)
            draft.Fail($"A file named {draft.NewName} already exists.");
    }

    private static CollectionMove MoveOf(Draft draft, CollectionSource source) =>
        new(source, new FileMove(draft.Request.FullPath, Path.Combine(source.Folder, draft.NewName)));

    // A poster keeps its number only while it already lies in the poster folder. A numbered file brought from
    // another folder is treated like a new one: its old number would clash with the numbers in this folder.
    private static bool IsKeeper(Draft draft, CollectionSource source) =>
        draft.Parsed!.Prefix.Length > 0 && UnsortedService.IsInFolder(source.Folder, draft.Request.FullPath);

    private static bool IsFileOf(Draft keeper, PosterFile poster) =>
        string.Equals(keeper.Parsed!.Name, poster.FileName, StringComparison.OrdinalIgnoreCase);

    private static int? NumberOf(NamedFile file) =>
        PosterFile.TryParse(file.Name, out var poster) ? poster.Number : null;

    private sealed class Draft(UnsortedRequest request)
    {
        public UnsortedRequest Request { get; } = request;
        public string Id { get; set; } = request.Id;
        public NamedFile? Parsed { get; set; }
        public string NewName { get; set; } = "";
        public int? PosterNumber { get; set; }
        public string? Problem { get; private set; }

        public bool IsOk => Problem is null;

        public void Fail(string problem) => Problem ??= problem;

        public UnsortedItem ToItem() => new(Request, IsOk ? NewName : "", IsOk ? PosterNumber : null, Problem);
    }

    private sealed record Slot(PosterFile? Existing, Draft? Draft);
}