using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MovieTools.Core;

public class IdFixJournal(string filePath)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string DefaultPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MovieTools", "last_fix.json");

    public bool HasEntries => Load().Count > 0;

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

        var temp = filePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(changes, Options), new UTF8Encoding(false));
        File.Move(temp, filePath, overwrite: true);
    }
}