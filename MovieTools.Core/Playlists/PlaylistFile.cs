using MovieTools.Core.Collections;
using MovieTools.Core.Files;

namespace MovieTools.Core.Playlists;

public static class PlaylistFile
{
    public static List<string> Read(string path) =>
    [
        .. File.ReadLines(path)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#'))
    ];

    public static void Save(string path, IEnumerable<string> tracks)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("The playlist file no longer exists. Nothing was saved.", path);

        AtomicFile.Replace(path, FileTemplates.Playlist(tracks));
    }
}