using MovieTools.Core.Settings;

namespace MovieTools.Core.Files;

/// <summary>Cheap "has anything changed" mark built from the last write times of files and folders.</summary>
public static class PathStamp
{
    public static string Of(params ReadOnlySpan<string> paths)
    {
        var stamps = new string[paths.Length];
        for (int i = 0; i < paths.Length; i++)
            stamps[i] = $"{paths[i]}:{LastWrite(paths[i]).Ticks}";

        return string.Join('|', stamps);
    }

    public static string OfCollections(AppSettings settings) =>
        Of(settings.MovieLogPath, settings.PostersFolder, settings.QuotesFolder, settings.PlaylistsFolder);

    private static DateTime LastWrite(string path) =>
        File.Exists(path) ? File.GetLastWriteTimeUtc(path)
        : Directory.Exists(path) ? Directory.GetLastWriteTimeUtc(path)
        : DateTime.MinValue;
}