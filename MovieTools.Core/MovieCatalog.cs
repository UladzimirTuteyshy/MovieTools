namespace MovieTools.Core;

public class MovieCatalog
{
    private FileStamp? _stamp;

    public List<MovieEntry> Entries { get; private set; } = [];

    public bool Refresh(string path)
    {
        var stamp = FileStamp.Of(path);
        if (stamp == _stamp) return false;

        Entries = stamp is null ? new List<MovieEntry>() : new MovieRepository(path).GetEntries();
        _stamp = stamp;
        return true;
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