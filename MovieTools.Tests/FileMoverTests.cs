using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class FileMoverTests : TempDirTests
{
    private string Make(string folder, params string[] names)
    {
        string path = PathOf(folder);
        Directory.CreateDirectory(path);
        foreach (var name in names)
            File.WriteAllBytes(Path.Combine(path, name), []);
        return path;
    }

    private static string[] Names(string folder) =>
        [.. Directory.GetFiles(folder).Select(path => Path.GetFileName(path)!).Order(StringComparer.Ordinal)];

    [Test]
    public void Apply_MovesFilesBetweenFolders()
    {
        string from = Make("From", "a.txt");
        string to = Make("To");

        new FileMover().Apply([new FileMove(Path.Combine(from, "a.txt"), Path.Combine(to, "b.txt"))]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Names(from), Is.Empty);
            Assert.That(Names(to), Is.EqualTo(["b.txt"]));
        }
    }

    [Test]
    public void Apply_ExistingTarget_ThrowsAndChangesNothing()
    {
        string from = Make("From", "a.txt");
        string to = Make("To", "b.txt");

        Assert.Throws<IOException>(() =>
            new FileMover().Apply([new FileMove(Path.Combine(from, "a.txt"), Path.Combine(to, "b.txt"))]));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Names(from), Is.EqualTo(["a.txt"]));
            Assert.That(Names(to), Is.EqualTo(["b.txt"]));
        }
    }

    [Test]
    public void Apply_TargetVacatedByEarlierMove_IsAllowed()
    {
        string folder = Make("Folder", "1.txt", "2.txt");

        new FileMover().Apply(
        [
            new FileMove(Path.Combine(folder, "1.txt"), Path.Combine(folder, "0.txt")),
            new FileMove(Path.Combine(folder, "2.txt"), Path.Combine(folder, "1.txt")),
        ]);

        Assert.That(Names(folder), Is.EqualTo(["0.txt", "1.txt"]));
    }

    [Test]
    public void Apply_FailureMidway_RollsBackAlreadyMovedFiles()
    {
        string from = Make("From", "a.txt", "b.txt");
        string to = Make("To");
        using var locked = new FileStream(Path.Combine(from, "b.txt"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Catch<IOException>(() => new FileMover().Apply(
        [
            new FileMove(Path.Combine(from, "a.txt"), Path.Combine(to, "a.txt")),
            new FileMove(Path.Combine(from, "b.txt"), Path.Combine(to, "b.txt")),
        ]));

        locked.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Names(from), Is.EqualTo(["a.txt", "b.txt"]));
            Assert.That(Names(to), Is.Empty);
        }
    }
}