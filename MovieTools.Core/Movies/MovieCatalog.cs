namespace MovieTools.Core.Movies;

public class MovieCatalog
{
    private readonly Lock _gate = new();
    private FileStamp? _stamp;

    public List<MovieEntry> Entries { get; private set; } = [];

    public bool Refresh(string path)
    {
        lock (_gate)
        {
            var stamp = FileStamp.Of(path);
            if (stamp == _stamp) return false;

            Entries = stamp is null ? [] : new MovieRepository(path).GetEntries();
            _stamp = stamp;
            return true;
        }
    }

    public List<string> ReadIds(string path)
    {
        Refresh(path);
        return [.. Entries.Select(entry => entry.Id).Distinct(StringComparer.OrdinalIgnoreCase)];
    }

    private record FileStamp(string Path, DateTime LastWriteUtc, long Length)
    {
        public static FileStamp? Of(string path)
        {
            if (!File.Exists(path)) return null;

            var info = new FileInfo(path);
            return new FileStamp(info.FullName, info.LastWriteTimeUtc, info.Length);
        }
    }
}