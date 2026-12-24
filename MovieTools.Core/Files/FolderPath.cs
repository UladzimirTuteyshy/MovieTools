namespace MovieTools.Core.Files;

public static class FolderPath
{
    public static bool Same(string first, string second) =>
        string.Equals(Normalize(first), Normalize(second), StringComparison.OrdinalIgnoreCase);

    /// <summary>True when the file lies directly in the folder, not in a subfolder.</summary>
    public static bool Contains(string folder, string path) =>
        Path.GetDirectoryName(Path.GetFullPath(path)) is { } directory && Same(directory, folder);

    public static List<string> ListFileNames(string folder) =>
        [.. Directory.EnumerateFiles(folder).Select(path => Path.GetFileName(path))];

    private static string Normalize(string folder) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder));
}