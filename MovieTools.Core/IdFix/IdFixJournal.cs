using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MovieTools.Core.Files;

namespace MovieTools.Core.IdFix;

public class IdFixJournal(string filePath)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string DefaultPath { get; } = Path.Combine(Path.GetTempPath(), "MovieTools_last_fix.json");

    public bool HasEntries
    {
        get
        {
            try
            {
                return Load().Count > 0;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }

    public List<IdFixChange> Load()
    {
        if (!File.Exists(filePath)) return [];

        try
        {
            return JsonSerializer.Deserialize<List<IdFixChange>>(File.ReadAllText(filePath, Encoding.UTF8), Options) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public void Save(IReadOnlyCollection<IdFixChange> changes)
    {
        if (changes.Count == 0)
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        AtomicFile.Write(filePath, JsonSerializer.Serialize(changes, Options));
    }

    public void Clear() => Save([]);
}