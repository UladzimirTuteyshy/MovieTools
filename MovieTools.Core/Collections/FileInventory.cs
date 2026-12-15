namespace MovieTools.Core.Collections;

/// <summary>A file of a collection: its id and a number counted inside it, or -1 when it could not be read.</summary>
public record FileEntry(string Id, int Count);

/// <summary>
/// Lists the files of a collection that belong to known ids, each with a number counted from its content
/// (tracks of a playlist, quotes of a quote file). A file is read again only when its length or write time changes.
/// </summary>
public class FileInventory(Func<string, int> count)
{
    public const int Unreadable = -1;

    private readonly Lock _gate = new();
    private Dictionary<string, Counted> _known = new(StringComparer.OrdinalIgnoreCase);

    private record Counted(long Length, long WriteTicks, int Count);

    public List<FileEntry> Read(CollectionSource source, IEnumerable<string> ids)
    {
        var wanted = ids.Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(id => id, StringComparer.OrdinalIgnoreCase);
        var entries = new List<FileEntry>();
        var current = new Dictionary<string, Counted>(StringComparer.OrdinalIgnoreCase);

        lock (_gate)
        {
            foreach (var file in EnumerateFiles(source))
            {
                if (!wanted.TryGetValue(Path.GetFileNameWithoutExtension(file.Name), out var id)) continue;

                if (CountOf(file) is { } counted)
                {
                    current[file.FullName] = counted;
                    entries.Add(new FileEntry(id, counted.Count));
                }
                else
                {
                    entries.Add(new FileEntry(id, Unreadable));
                }
            }

            _known = current;
        }

        return [.. entries.OrderBy(entry => entry.Id, StringComparer.OrdinalIgnoreCase)];
    }

    private Counted? CountOf(FileInfo file)
    {
        if (_known.TryGetValue(file.FullName, out var known)
            && known.Length == file.Length
            && known.WriteTicks == file.LastWriteTimeUtc.Ticks)
            return known;

        try
        {
            return new Counted(file.Length, file.LastWriteTimeUtc.Ticks, count(file.FullName));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static IEnumerable<FileInfo> EnumerateFiles(CollectionSource source) =>
        new DirectoryInfo(source.Folder).EnumerateFiles()
            .Where(file => file.Extension.Equals(source.Naming.Extension, StringComparison.OrdinalIgnoreCase));
}