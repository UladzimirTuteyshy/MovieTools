namespace MovieTools.Core.Collections;

/// <summary>A file of a collection: its id, the number of its items (-1 when unreadable) and the items themselves.</summary>
public record FileEntry(string Id, int Count, IReadOnlyList<string> Items);

public class FileInventory(Func<string, IReadOnlyList<string>> read)
{
    public const int Unreadable = -1;

    private readonly Lock _gate = new();
    private Dictionary<string, Counted> _known = new(StringComparer.OrdinalIgnoreCase);

    private record Counted(long Length, long WriteTicks, IReadOnlyList<string> Items);

    public List<FileEntry> Read(CollectionSource source, IEnumerable<string> ids)
    {
        var next = new Dictionary<string, Counted>(StringComparer.OrdinalIgnoreCase);
        var entries = new List<FileEntry>();

        lock (_gate)
        {
            foreach (string id in ids.OrderBy(id => id, StringComparer.OrdinalIgnoreCase))
            {
                var file = new FileInfo(source.PathOf(id));
                if (!file.Exists) continue;

                Counted? counted = Load(file);
                if (counted is null)
                {
                    entries.Add(new FileEntry(id, Unreadable, []));
                    continue;
                }

                next[file.FullName] = counted;
                entries.Add(new FileEntry(id, counted.Items.Count, counted.Items));
            }

            _known = next;
        }

        return entries;
    }

    private Counted? Load(FileInfo file)
    {
        long ticks = file.LastWriteTimeUtc.Ticks;
        if (_known.TryGetValue(file.FullName, out Counted? known)
            && known.Length == file.Length && known.WriteTicks == ticks)
            return known;

        try
        {
            return new Counted(file.Length, ticks, read(file.FullName));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}