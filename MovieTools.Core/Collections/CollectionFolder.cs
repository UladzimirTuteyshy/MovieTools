using System.Text;

namespace MovieTools.Core.Collections;

public record ScanResult(List<string> Missing, List<string> Orphans);

public class CollectionFolder(string folder, string extension)
{
    private static readonly UTF8Encoding Utf8 = new(false);

    public static ScanResult Compare(IEnumerable<string> existingIds, IEnumerable<string> wantedIds)
    {
        var existing = existingIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var wanted = wantedIds.ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new ScanResult(
            [.. wanted.Where(id => !existing.Contains(id)).Order(StringComparer.OrdinalIgnoreCase)],
            [.. existing.Where(id => !wanted.Contains(id)).Order(StringComparer.OrdinalIgnoreCase)]);
    }

    public ScanResult Scan(IEnumerable<string> ids) => Compare(EnumerateIds(), ids);

    public List<string> Create(IEnumerable<string> ids, string content)
    {
        var list = ids.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        EnsureCanCreate(list);

        var created = new List<string>();
        try
        {
            foreach (var id in list)
            {
                WriteNew(PathOf(id), content);
                created.Add(id);
            }
        }
        catch
        {
            foreach (var id in created)
                File.Delete(PathOf(id));
            throw;
        }

        return created;
    }

    private void EnsureCanCreate(List<string> ids)
    {
        var invalid = ids.FirstOrDefault(id => id.Length == 0 || id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0);
        if (invalid is not null)
            throw new ArgumentException($"\"{invalid}\" cannot be used as a file name.");

        var existing = ids.FirstOrDefault(id => File.Exists(PathOf(id)));
        if (existing is not null)
            throw new IOException($"File {existing}{extension} already exists. Nothing was created.");
    }

    private static void WriteNew(string path, string content)
    {
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(Utf8.GetBytes(content));
    }

    private IEnumerable<string> EnumerateIds() =>
        Directory.EnumerateFiles(folder)
            .Where(path => path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            .Select(path => Path.GetFileNameWithoutExtension(path)!);

    private string PathOf(string id) => Path.Combine(folder, id + extension);
}