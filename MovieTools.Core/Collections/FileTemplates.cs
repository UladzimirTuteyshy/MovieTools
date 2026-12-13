namespace MovieTools.Core.Collections;

public static class FileTemplates
{
    public const string QuoteExtension = ".md";
    public const string PlaylistExtension = ".m3u8";

    public static string Quote { get; } = string.Join(Environment.NewLine,
    "", "|**Localized**|**Original**|", "|-|-|", "| | |", "");

    public static string Playlist(IEnumerable<string> tracks) =>
        string.Join(Environment.NewLine,
            ["#EXTM3U", .. tracks.Distinct(StringComparer.OrdinalIgnoreCase), ""]);
}