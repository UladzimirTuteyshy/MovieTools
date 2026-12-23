using MovieTools.Core.Collections;
using MovieTools.Core.Files;
using MovieTools.Core.Posters;

namespace MovieTools.Core.Unsorted;

/// <summary>Gives new posters their numbers: at the end of the folder or at the places the user typed.</summary>
internal static class PosterNumbering
{
    public static void Assign(
        List<UnsortedDraft> drafts, CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        var valid = drafts.Where(draft => draft.IsOk).ToList();

        foreach (var keeper in valid.Where(draft => IsKeeper(draft, source) && draft.Request.Number is not null))
            keeper.Fail("This poster already has a number.");

        var keepers = valid.Where(draft => draft.IsOk && IsKeeper(draft, source)).ToList();
        var fresh = valid.Where(draft => draft.IsOk && !IsKeeper(draft, source)).ToList();

        if (fresh.Any(draft => draft.Request.Number is not null))
            Insert(drafts, keepers, fresh, state, source, moves);
        else
            Append(keepers, fresh, state, source, moves);
    }

    private static void Append(
        List<UnsortedDraft> keepers, List<UnsortedDraft> fresh,
        CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        foreach (var keeper in keepers)
        {
            keeper.PosterNumber = NumberOf(keeper.Parsed!);
            keeper.NewName = keeper.Parsed!.Prefix + keeper.Id + keeper.Parsed.Extension;
            moves.Add(keeper.MoveTo(source));
        }

        int next = state.NextNumber;
        foreach (var draft in fresh)
        {
            draft.PosterNumber = next;
            draft.NewName = new PosterFile(next++, draft.Id + draft.Parsed!.Extension).FileName;
            moves.Add(draft.MoveTo(source));
        }
    }

    private static void Insert(
        List<UnsortedDraft> all, List<UnsortedDraft> keepers, List<UnsortedDraft> fresh,
        CollectionState state, CollectionSource source, List<CollectionMove> moves)
    {
        var typed = fresh.Where(draft => draft.Request.Number is not null).ToList();

        if (BlockReason(all, state, source) is { } reason)
        {
            typed.ForEach(draft => draft.Fail(reason));
            return;
        }

        int total = state.NumberedPosters.Count + fresh.Count;
        CheckTypedNumbers(typed, total);
        if (typed.Exists(draft => !draft.IsOk)) return;

        var slots = FillSlots(total, typed, keepers, fresh, state);
        for (int i = 0; i < slots.Length; i++)
            Place(slots[i], i + 1, source, moves);
    }

    private static void CheckTypedNumbers(List<UnsortedDraft> typed, int total)
    {
        foreach (var draft in typed.Where(draft => draft.Request.Number is < 1 || draft.Request.Number > total))
            draft.Fail($"Number must be from 1 to {total}.");

        var twice = typed.Where(draft => draft.IsOk)
            .GroupBy(draft => draft.Request.Number)
            .Where(group => group.Count() > 1)
            .ToList();

        foreach (var group in twice)
            foreach (var draft in group)
                draft.Fail($"Number {group.Key} is chosen twice.");
    }

    // Typed numbers take their places first, everything else fills the gaps in the old order.
    private static Slot[] FillSlots(
        int total, List<UnsortedDraft> typed, List<UnsortedDraft> keepers, List<UnsortedDraft> fresh,
        CollectionState state)
    {
        var slots = new Slot[total];
        foreach (var draft in typed)
            slots[draft.Request.Number!.Value - 1] = new Slot(null, draft);

        var queue = new Queue<Slot>(
            state.NumberedPosters.OrderBy(poster => poster.Number)
                .Select(poster => new Slot(poster, keepers.FirstOrDefault(keeper => IsFileOf(keeper, poster))))
                .Concat(fresh.Where(draft => draft.Request.Number is null).Select(draft => new Slot(null, draft))));

        for (int i = 0; i < slots.Length; i++)
            slots[i] ??= queue.Dequeue();

        return slots;
    }

    private static string? BlockReason(List<UnsortedDraft> all, CollectionState state, CollectionSource source)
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
            moves.Add(placed.MoveTo(source));
        }
        else if (!string.Equals(slot.Existing!.FileName, newName, StringComparison.Ordinal))
        {
            moves.Add(new CollectionMove(source, new FileMove(
                Path.Combine(source.Folder, slot.Existing.FileName), Path.Combine(source.Folder, newName))));
        }
    }

    // A poster keeps its number only while it already lies in the poster folder. A numbered file brought from
    // another folder is treated like a new one: its old number would clash with the numbers in this folder.
    private static bool IsKeeper(UnsortedDraft draft, CollectionSource source) =>
        draft.Parsed!.Prefix.Length > 0 && UnsortedService.IsInFolder(source.Folder, draft.Request.FullPath);

    private static bool IsFileOf(UnsortedDraft keeper, PosterFile poster) =>
        string.Equals(keeper.Parsed!.Name, poster.FileName, StringComparison.OrdinalIgnoreCase);

    private static int? NumberOf(NamedFile file) =>
        PosterFile.TryParse(file.Name, out var poster) ? poster.Number : null;

    private sealed record Slot(PosterFile? Existing, UnsortedDraft? Draft);
}