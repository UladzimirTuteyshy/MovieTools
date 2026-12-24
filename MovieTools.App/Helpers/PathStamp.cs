using MovieTools.Core.Settings;

namespace MovieTools.App.Helpers;

internal static class PathStamp
{
    public static string Of(params ReadOnlySpan<string> paths)
    {
        var stamps = new string[paths.Length];
        for (int i = 0; i < paths.Length; i++)
            stamps[i] = $"{paths[i]}:{LastWrite(paths[i]).Ticks}";

        return string.Join('|', stamps);
    }

    private static DateTime LastWrite(string path) =>
        File.Exists(path) ? File.GetLastWriteTimeUtc(path)
        : Directory.Exists(path) ? Directory.GetLastWriteTimeUtc(path)
        : DateTime.MinValue;

    public static string OfCollections(AppSettings settings) =>
        Of(settings.MovieLogPath, settings.PostersFolder, settings.QuotesFolder, settings.PlaylistsFolder);
}