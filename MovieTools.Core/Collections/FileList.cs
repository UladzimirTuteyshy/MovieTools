namespace MovieTools.Core.Collections;

public static class FileList
{
    public static List<FileEntry> Arrange(
        IEnumerable<FileEntry> entries, string search, bool byCount, bool descending)
    {
        string filter = search.Trim().Replace(' ', '_');
        if (filter.Length > 0)
            entries = entries.Where(entry => entry.Id.Contains(filter, StringComparison.OrdinalIgnoreCase));

        var comparer = StringComparer.OrdinalIgnoreCase;
        if (!byCount)
        {
            return [.. descending
                ? entries.OrderByDescending(entry => entry.Id, comparer)
                : entries.OrderBy(entry => entry.Id, comparer)];
        }

        var ordered = descending
            ? entries.OrderByDescending(entry => entry.Count)
            : entries.OrderBy(entry => entry.Count);
        return [.. ordered.ThenBy(entry => entry.Id, comparer)];
    }

    public static int CountItems(IEnumerable<FileEntry> entries) =>
        entries.Sum(entry => Math.Max(entry.Count, 0));

    public static int CountDistinctItems(IEnumerable<FileEntry> entries) =>
        entries.SelectMany(entry => entry.Items).Distinct(StringComparer.OrdinalIgnoreCase).Count();
}