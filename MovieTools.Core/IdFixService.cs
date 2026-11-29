namespace MovieTools.Core;

public record CollectionSource(string Name, string Folder, CollectionNaming Naming);

public record IdFixRow(
    string Collection, string Folder, string OldName, List<string> NewNames, int? Distance, bool Confident);

public record IdFixReport(List<IdFixRow> Rows, int NoMatch, List<string> Skipped);

public record IdFixChange(string Collection, string Folder, string OldName, string NewName);

public record IdFixOutcome(int Renamed, List<string> Errors);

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
        int renamed = 0;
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
                renamed += new FileRenamer(group.Key.Folder).Apply(renames).Count;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add($"{group.Key.Collection}: {ex.Message}");
            }
        }

        return new IdFixOutcome(renamed, errors);
    }

    private static bool TryListNames(string folder, out List<string> names)
    {
        names = [];
        if (!Directory.Exists(folder)) return false;

        try
        {
            names = [.. Directory.EnumerateFiles(folder).Select(path => Path.GetFileName(path)!)];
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