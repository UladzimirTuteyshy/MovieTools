namespace MovieTools.Core;

public record ScanResult(List<string> Missing, List<string> Orphans);

public class CollectionScanner(string folder, string extension)
{
    public ScanResult Scan(IEnumerable<string> ids)
    {
        var idSet = ids.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var existing = Directory.EnumerateFiles(folder, "*" + extension)
            .Select(p => Path.GetFileNameWithoutExtension(p)!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missing = idSet.Where(id => !existing.Contains(id)).Order().ToList();
        var orphans = existing.Where(f => !idSet.Contains(f)).Order().ToList();

        return new ScanResult(missing, orphans);
    }
}