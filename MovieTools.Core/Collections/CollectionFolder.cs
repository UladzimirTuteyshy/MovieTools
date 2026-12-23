using System.Text;
using MovieTools.Core.Files;

namespace MovieTools.Core.Collections;

public record ScanResult(List<string> Missing, List<string> Orphans);

public class CollectionFolder(string folder, string extension)
{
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

        var created = new List<string>(list.Count);
        try
        {
            foreach (var id in list)
            {
                WriteNew(PathOf(id), content);
                created.Add(id);
            }
        }
        catch (Exception ex)
        {
            var left = Rollback.Run(created, id => File.Delete(PathOf(id)));
            if (left.Count == 0) throw;

            throw Rollback.Failure(ex, left.Select(id => id + extension));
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
        try
        {
            stream.Write(Encoding.UTF8.GetBytes(content));
            stream.Flush();
        }
        catch
        {
            stream.Dispose();
            Rollback.Run([path], File.Delete);
            throw;
        }
    }

    private IEnumerable<string> EnumerateIds() =>
        Directory.EnumerateFiles(folder)
            .Where(path => path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            .Select(path => Path.GetFileNameWithoutExtension(path)!);

    private string PathOf(string id) => Path.Combine(folder, id + extension);
}