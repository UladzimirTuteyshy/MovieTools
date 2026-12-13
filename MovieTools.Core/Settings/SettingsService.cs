using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MovieTools.Core.Settings;

public class SettingsService(string? filePath = null)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string FilePath { get; } = filePath ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MovieTools", "settings.json");

    public AppSettings Load()
    {
        if (!File.Exists(FilePath))
            return CreateDefaults();

        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath, Encoding.UTF8), Options)
                ?? new AppSettings();
        }
        catch (JsonException)
        {
            File.Move(FilePath, FilePath + ".bad", overwrite: true);
            return CreateDefaults();
        }
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

        var temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(settings, Options), new UTF8Encoding(false));
        File.Move(temp, FilePath, overwrite: true);
    }

    private AppSettings CreateDefaults()
    {
        var defaults = new AppSettings();
        Save(defaults);
        return defaults;
    }
}