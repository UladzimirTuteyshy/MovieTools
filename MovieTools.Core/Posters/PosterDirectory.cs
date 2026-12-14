namespace MovieTools.Core.Posters;

internal static class PosterDirectory
{
    private const string Extension = ".jpg";

    private static readonly HashSet<string> ConvertibleExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpeg", ".bmp", ".tif", ".tiff" };

    public static IEnumerable<string> EnumerateJpgNames(string folder) =>
        Directory.EnumerateFiles(folder)
            .Select(path => Path.GetFileName(path)!)
            .Where(name => name.EndsWith(Extension, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<FileInfo> EnumerateJpgFiles(string folder) =>
        new DirectoryInfo(folder).EnumerateFiles()
            .Where(file => file.Name.EndsWith(Extension, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<FileInfo> EnumerateConvertibleFiles(string folder) =>
        new DirectoryInfo(folder).EnumerateFiles()
            .Where(file => ConvertibleExtensions.Contains(file.Extension));
}