using MovieTools.Core.Collections;
using System.Text;

namespace MovieTools.Core.Playlists;

public static class PlaylistFile
{
    private static readonly UTF8Encoding Utf8 = new(false);

    public static List<string> Read(string path) => [.. Tracks(path)];

    public static int Count(string path) => Tracks(path).Count();

    public static void Save(string path, IEnumerable<string> tracks)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("The playlist file no longer exists. Nothing was saved.", path);

        string temp = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temp, FileTemplates.Playlist(tracks), Utf8);
            File.Replace(temp, path, null);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }
    }

    private static IEnumerable<string> Tracks(string path) =>
        File.ReadLines(path, Utf8)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#'));
}