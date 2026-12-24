using MovieTools.Core.Collections;
using MovieTools.Core.Files;

namespace MovieTools.Core.IdFix;

public record IdFixRow(
    string Collection, string Folder, string OldName, List<string> NewNames, int? Distance, bool Confident)
{
    public bool NeedsReview => !Confident || Distance > 0;

    public string? Hint =>
        !Confident ? "Several possible matches: pick the right name and tick the row."
        : Distance > 0 ? "The names differ by letters, not only by punctuation: check before applying."
        : null;
}

public record IdFixReport(List<IdFixRow> Rows, int NoMatch, List<string> Skipped);

public record IdFixChange(string Collection, string Folder, string OldName, string NewName);

public record IdFixOutcome(List<IdFixChange> Done, List<string> Errors)
{
    public int Renamed => Done.Count;
}

public static class IdFixService
{
    public static IdFixReport Build(IEnumerable<CollectionSource> sources, IEnumerable<string> ids)
    {
        var idList = ids.ToList();
        var rows = new List<IdFixRow>();
        var skipped = new List<string>();
        int noMatch = 0;

        foreach (var source in sources)
        {
            if (!TryListNames(source.Folder, out var names))
            {
                skipped.Add(source.Name);
                continue;
            }

            var plan = IdFixPlanner.Plan(names, source.Naming, idList);

            rows.AddRange(plan.Confident.Select(match =>
                new IdFixRow(source.Name, source.Folder, match.OldName, [match.NewName], match.Distance, true)));
            rows.AddRange(plan.Unresolved.Where(choice => choice.NewNames.Count > 0).Select(choice =>
                new IdFixRow(source.Name, source.Folder, choice.OldName, choice.NewNames, null, false)));
            noMatch += plan.Unresolved.Count(choice => choice.NewNames.Count == 0);
        }

        return new IdFixReport(rows, noMatch, skipped);
    }

    public static IdFixOutcome Apply(IEnumerable<IdFixChange> changes)
    {
        var done = new List<IdFixChange>();
        var errors = new List<string>();

        foreach (var group in changes.GroupBy(change => (change.Collection, change.Folder)))
        {
            var renames = group.Select(change => new FileRename(change.OldName, change.NewName)).ToList();

            if (FindDuplicateTarget(renames) is { } duplicate)
            {
                errors.Add($"{group.Key.Collection}: two files cannot get the same name \"{duplicate}\".");
                continue;
            }

            try
            {
                new FileRenamer(group.Key.Folder).Apply(renames);
                done.AddRange(group);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add($"{group.Key.Collection}: {ex.Message}");
            }
        }

        return new IdFixOutcome(done, errors);
    }

    public static IdFixOutcome Apply(IEnumerable<IdFixChange> changes, IdFixJournal journal)
    {
        var outcome = Apply(changes);
        if (outcome.Done.Count > 0)
            TrySave(journal, outcome.Done, outcome.Errors);

        return outcome;
    }

    public static IdFixOutcome Undo(IdFixJournal journal)
    {
        var changes = journal.Load();
        var outcome = Apply(changes.Select(Reverse));

        var undone = outcome.Done.Select(Reverse).ToHashSet();
        TrySave(journal, [.. changes.Where(change => !undone.Contains(change))], outcome.Errors);

        return outcome;
    }

    private static void TrySave(IdFixJournal journal, IReadOnlyCollection<IdFixChange> changes, List<string> errors)
    {
        try
        {
            journal.Save(changes);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            errors.Add($"The undo history was not saved: {ex.Message}");
        }
    }

    private static IdFixChange Reverse(IdFixChange change) =>
        change with { OldName = change.NewName, NewName = change.OldName };

    internal static bool TryListNames(string folder, out List<string> names)
    {
        names = [];
        if (!Directory.Exists(folder)) return false;

        try
        {
            names = FolderPath.ListFileNames(folder);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static string? FindDuplicateTarget(List<FileRename> renames) =>
        renames.GroupBy(rename => rename.NewName, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1)?.Key;
}