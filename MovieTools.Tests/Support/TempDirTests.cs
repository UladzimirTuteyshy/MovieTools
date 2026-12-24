namespace MovieTools.Tests.Support;

public abstract class TempDirTests
{
    protected string Dir { get; private set; } = "";

    [SetUp]
    public void CreateDir()
    {
        Dir = Path.Combine(Path.GetTempPath(), "MovieTools_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Dir);
    }

    [TearDown]
    public void DeleteDir() => Directory.Delete(Dir, true);

    protected string PathOf(string name) => Path.Combine(Dir, name);

    protected string[] FileNames() => FileNames(Dir);

    protected static string[] FileNames(string folder) =>
        [.. Directory.GetFiles(folder).Select(path => Path.GetFileName(path)!).Order(StringComparer.Ordinal)];

    protected string MakeFolder(string name, params string[] files)
    {
        string path = PathOf(name);
        Directory.CreateDirectory(path);
        foreach (var file in files)
            File.WriteAllBytes(Path.Combine(path, file), []);
        return path;
    }

    protected void Touch(params string[] names)
    {
        foreach (var name in names)
            File.WriteAllBytes(PathOf(name), []);
    }
}