using MovieTools.Core.Collections;
using MovieTools.Core.Files;

namespace MovieTools.Core.Unsorted;

public static class UnsortedPlanner
{
    public static UnsortedPlan Plan(
        IReadOnlyList<UnsortedRequest> requests, IReadOnlyDictionary<string, CollectionState> states)
    {
        var drafts = requests.Select(request => new UnsortedDraft(request)).ToList();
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
                PosterNumbering.Assign(list, state, source, moves);
            else
                NameByIdOnly(list, source, moves);

            CheckTargets(list, state, source, moves);
        }

        var plan = new UnsortedPlan([.. drafts.Select(draft => draft.ToItem())], moves);
        return plan.IsValid ? plan : plan with { Moves = [] };
    }

    private static void CheckIds(List<UnsortedDraft> drafts, CollectionState state)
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

    private static void NameByIdOnly(List<UnsortedDraft> drafts, CollectionSource source, List<CollectionMove> moves)
    {
        foreach (var draft in drafts.Where(draft => draft.IsOk).ToList())
        {
            if (draft.Request.Number is not null)
            {
                draft.Fail("Numbers are only used for posters.");
                continue;
            }

            draft.NewName = draft.Id + draft.Parsed!.Extension;
            moves.Add(draft.MoveTo(source));
        }
    }

    private static void CheckTargets(
        List<UnsortedDraft> drafts, CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        var vacated = moves
            .Where(move => move.Source == source && FolderPath.Contains(source.Folder, move.Move.From))
            .Select(move => Path.GetFileName(move.Move.From))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var taken = drafts
            .Where(draft => draft.IsOk && state.FileNames.Contains(draft.NewName) && !vacated.Contains(draft.NewName))
            .ToList();

        foreach (var draft in taken)
            draft.Fail($"A file named {draft.NewName} already exists.");
    }
}