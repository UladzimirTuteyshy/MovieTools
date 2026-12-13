using NUnit.Framework;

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

    protected string[] FileNames() =>
        [.. Directory.GetFiles(Dir).Select(path => Path.GetFileName(path)!).Order(StringComparer.Ordinal)];

    protected void Touch(params string[] names)
    {
        foreach (var name in names)
            File.WriteAllBytes(PathOf(name), []);
    }
}