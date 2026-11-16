using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MovieTools.Core;

public static class SnapshotService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // кириллица читаемо, не \u0414
    };

    public static string Save(IEnumerable<MovieEntry> entries, string folder)
    {
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, $"id_snapshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.json");
        File.WriteAllText(path, JsonSerializer.Serialize(entries, Options), new UTF8Encoding(false));
        return path;
    }
}