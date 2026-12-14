namespace MovieTools.Core.Posters;

internal static class PosterDirectory
{
    private const string Extension = ".jpg";

    public static IEnumerable<string> EnumerateJpgNames(string folder) =>
        Directory.EnumerateFiles(folder)
            .Select(path => Path.GetFileName(path)!)
            .Where(name => name.EndsWith(Extension, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<FileInfo> EnumerateJpgFiles(string folder) =>
        new DirectoryInfo(folder).EnumerateFiles()
            .Where(file => file.Name.EndsWith(Extension, StringComparison.OrdinalIgnoreCase));
}