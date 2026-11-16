using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace MovieTools.Core;

public class SettingsService(string? filePath = null)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // кириллица в путях читаема
    };

    public string FilePath { get; } = filePath ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MovieTools", "settings.json");

    public AppSettings Load()
    {
        if (!File.Exists(FilePath))
        {
            var defaults = new AppSettings();
            Save(defaults);
            return defaults;
        }

        try
        {
            return JsonSerializer.Deserialize<AppSettings>(
                File.ReadAllText(FilePath, Encoding.UTF8), Options) ?? new AppSettings();
        }
        catch (JsonException)
        {
            // файл испорчен вручную: оставляем его копию и начинаем с умолчаний
            File.Move(FilePath, FilePath + ".bad", overwrite: true);
            var defaults = new AppSettings();
            Save(defaults);
            return defaults;
        }
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

        // сначала временный файл, потом замена: сбой посреди записи не испортит настройки
        var tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(settings, Options), new UTF8Encoding(false));
        File.Move(tmp, FilePath, overwrite: true);
    }
}