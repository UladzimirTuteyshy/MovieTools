using MovieTools.Core.Files;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Files;

public class FileMoverTests : TempDirTests
{
    [Test]
    public void Apply_MovesFilesBetweenFolders()
    {
        string from = MakeFolder("From", "a.txt");
        string to = MakeFolder("To");

        FileMover.Apply([new FileMove(Path.Combine(from, "a.txt"), Path.Combine(to, "b.txt"))]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(from), Is.Empty);
            Assert.That(FileNames(to), Is.EqualTo(["b.txt"]));
        }
    }

    [Test]
    public void Apply_ExistingTarget_ThrowsAndChangesNothing()
    {
        string from = MakeFolder("From", "a.txt");
        string to = MakeFolder("To", "b.txt");

        Assert.Throws<IOException>(() =>
            FileMover.Apply([new FileMove(Path.Combine(from, "a.txt"), Path.Combine(to, "b.txt"))]));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(from), Is.EqualTo(["a.txt"]));
            Assert.That(FileNames(to), Is.EqualTo(["b.txt"]));
        }
    }

    [Test]
    public void Apply_TargetVacatedByEarlierMove_IsAllowed()
    {
        string folder = MakeFolder("Folder", "1.txt", "2.txt");

        FileMover.Apply(
        [
            new FileMove(Path.Combine(folder, "1.txt"), Path.Combine(folder, "0.txt")),
            new FileMove(Path.Combine(folder, "2.txt"), Path.Combine(folder, "1.txt")),
        ]);

        Assert.That(FileNames(folder), Is.EqualTo(["0.txt", "1.txt"]));
    }

    [Test]
    public void Apply_FailureMidway_RollsBackAlreadyMovedFiles()
    {
        string from = MakeFolder("From", "a.txt", "b.txt");
        string to = MakeFolder("To");
        using var locked = new FileStream(Path.Combine(from, "b.txt"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Catch<IOException>(() => FileMover.Apply(
        [
            new FileMove(Path.Combine(from, "a.txt"), Path.Combine(to, "a.txt")),
            new FileMove(Path.Combine(from, "b.txt"), Path.Combine(to, "b.txt")),
        ]));

        locked.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(from), Is.EqualTo(["a.txt", "b.txt"]));
            Assert.That(FileNames(to), Is.Empty);
        }
    }
}