using System.Text;
using MovieTools.Core.Collections;

namespace MovieTools.Core.Playlists;

public record RelinkScan(List<string> Playlists, int Tracks, List<string> Errors);

public record RelinkResult(int Playlists, int Tracks, List<string> Errors);

/// <summary>
/// Points the tracks of the playlists to another folder after the music folder was moved or renamed:
/// every path that starts with the old folder gets the new folder instead. All other lines stay as they are.
/// </summary>
public static class PlaylistRelinker
{
    private static readonly UTF8Encoding Utf8 = new(false);

    public static string? Rebase(string track, string oldFolder, string newFolder) =>
        RestAfter(track, oldFolder) is { } rest
            ? Path.Combine(Path.TrimEndingDirectorySeparator(newFolder), rest)
            : null;

    public static RelinkScan Scan(string playlistsFolder, string oldFolder)
    {
        var playlists = new List<string>();
        var errors = new List<string>();
        int tracks = 0;

        foreach (string path in PlaylistPaths(playlistsFolder))
        {
            try
            {
                int count = File.ReadLines(path, Utf8).Count(line => IsTrackUnder(line, oldFolder));
                if (count == 0) continue;

                playlists.Add(path);
                tracks += count;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add($"{Path.GetFileName(path)}: {ex.Message}");
            }
        }

        return new RelinkScan(playlists, tracks, errors);
    }

    public static RelinkResult Apply(RelinkScan scan, string oldFolder, string newFolder)
    {
        var errors = new List<string>();
        int playlists = 0;
        int tracks = 0;

        foreach (string path in scan.Playlists)
        {
            try
            {
                int changed = Rewrite(path, oldFolder, newFolder);
                if (changed == 0) continue;

                playlists++;
                tracks += changed;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add($"{Path.GetFileName(path)}: {ex.Message}");
            }
        }

        return new RelinkResult(playlists, tracks, errors);
    }

    private static int Rewrite(string path, string oldFolder, string newFolder)
    {
        string[] lines = File.ReadAllLines(path, Utf8);
        int changed = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string track = lines[i].Trim();
            if (track.Length == 0 || track[0] == '#') continue;
            if (Rebase(track, oldFolder, newFolder) is not { } moved) continue;

            lines[i] = moved;
            changed++;
        }

        if (changed == 0) return 0;

        string temp = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllLines(temp, lines, Utf8);
            File.Replace(temp, path, null);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }

        return changed;
    }

    private static bool IsTrackUnder(string line, string folder)
    {
        string track = line.Trim();
        return track.Length > 0 && track[0] != '#' && RestAfter(track, folder) is not null;
    }

    // The part of the track path below the folder, or null when the track is not inside it.
    // "D:\Music" must not match "D:\Music2", so the folder has to end at a separator.
    private static string? RestAfter(string track, string folder)
    {
        string path = track.Replace('/', '\\');
        string root = Path.TrimEndingDirectorySeparator(folder.Replace('/', '\\'));
        if (root.Length == 0 || !path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return null;

        string rest = path[root.Length..];
        bool atBoundary = root[^1] == '\\' || (rest.Length > 0 && rest[0] == '\\');
        string trimmed = rest.TrimStart('\\');

        return atBoundary && trimmed.Length > 0 ? trimmed : null;
    }

    private static IEnumerable<string> PlaylistPaths(string folder) =>
        new DirectoryInfo(folder).EnumerateFiles()
            .Where(file => file.Extension.Equals(CollectionNaming.Playlists.Extension, StringComparison.OrdinalIgnoreCase))
            .Select(file => file.FullName)
            .Order(StringComparer.OrdinalIgnoreCase);
}