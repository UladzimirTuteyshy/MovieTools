using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MovieTools.Core.Posters;

/// <summary>
/// Remembers the pixel size of every poster between runs, so unchanged files are not opened again.
/// A file counts as unchanged while its length and last write time stay the same.
/// </summary>
public class PosterSizeCache(string? filePath = null)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly Lock _gate = new();
    private readonly string _path = filePath ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MovieTools", "poster_sizes.json");
    private Dictionary<string, Entry> _entries = new(StringComparer.OrdinalIgnoreCase);
    private bool _loaded;

    public record Entry(long Length, long WriteTicks, int Width, int Height)
    {
        public bool Matches(FileInfo file) =>
            Length == file.Length && WriteTicks == file.LastWriteTimeUtc.Ticks;
    }

    public (int Width, int Height)? Find(FileInfo file)
    {
        lock (_gate)
        {
            EnsureLoaded();
            return _entries.TryGetValue(file.FullName, out var entry) && entry.Matches(file)
                ? (entry.Width, entry.Height)
                : null;
        }
    }

    public void Commit(IEnumerable<(FileInfo File, int Width, int Height)> seen)
    {
        var current = seen.ToDictionary(
            item => item.File.FullName,
            item => new Entry(item.File.Length, item.File.LastWriteTimeUtc.Ticks, item.Width, item.Height),
            StringComparer.OrdinalIgnoreCase);

        lock (_gate)
        {
            EnsureLoaded();
            if (SameAs(current)) return;

            _entries = current;
            Save();
        }
    }

    private bool SameAs(Dictionary<string, Entry> other) =>
        other.Count == _entries.Count
        && other.All(pair => _entries.TryGetValue(pair.Key, out var entry) && entry == pair.Value);

    private void EnsureLoaded()
    {
        if (_loaded) return;

        _loaded = true;
        try
        {
            if (!File.Exists(_path)) return;

            var stored = JsonSerializer.Deserialize<Dictionary<string, Entry>>(
                File.ReadAllText(_path, Encoding.UTF8), Options);

            if (stored is not null)
                _entries = new(stored.Where(pair => pair.Value is not null), StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            _entries = new(StringComparer.OrdinalIgnoreCase);
        }
    }

    private void Save()
    {
        string temp = _path + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(temp, JsonSerializer.Serialize(_entries, Options), new UTF8Encoding(false));
            File.Move(temp, _path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // The cache only speeds things up: a failed save costs one slower start.
            try
            {
                File.Delete(temp);
            }
            catch (Exception cleanup) when (cleanup is IOException or UnauthorizedAccessException)
            {
                // Nothing more can be done: the leftover is harmless.
            }
        }
    }
}