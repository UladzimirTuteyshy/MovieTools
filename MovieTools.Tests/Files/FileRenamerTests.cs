using MovieTools.Core.Files;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Files;

public class FileRenamerTests : TempDirTests
{
    private FileRenamer Renamer => new(Dir);

    [Test]
    public void Apply_RenamesFilesAndReturnsPerformedRenames()
    {
        Touch("a.txt", "b.txt");
        FileRename[] renames = [new("a.txt", "x.txt"), new("b.txt", "y.txt")];

        var done = Renamer.Apply(renames);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(done, Is.EqualTo(renames));
            Assert.That(FileNames(), Is.EqualTo(["x.txt", "y.txt"]));
        }
    }

    [Test]
    public void Apply_NoRenames_ChangesNothing()
    {
        Touch("a.txt");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Renamer.Apply([]), Is.Empty);
            Assert.That(FileNames(), Is.EqualTo(["a.txt"]));
        }
    }

    [Test]
    public void Apply_ExistingTarget_ThrowsAndChangesNothing()
    {
        Touch("a.txt", "b.txt");

        Assert.Throws<IOException>(() => Renamer.Apply([new FileRename("a.txt", "b.txt")]));

        Assert.That(FileNames(), Is.EqualTo(["a.txt", "b.txt"]));
    }

    [Test]
    public void Apply_TargetVacatedByEarlierRename_IsAllowed()
    {
        Touch("1.txt", "2.txt");

        Renamer.Apply([new FileRename("1.txt", "0.txt"), new FileRename("2.txt", "1.txt")]);

        Assert.That(FileNames(), Is.EqualTo(["0.txt", "1.txt"]));
    }

    [Test]
    public void Apply_FailureMidway_RollsBackAlreadyRenamedFiles()
    {
        Touch("a.txt", "b.txt");
        using var locked = new FileStream(PathOf("b.txt"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Catch<IOException>(() =>
            Renamer.Apply([new FileRename("a.txt", "x.txt"), new FileRename("b.txt", "y.txt")]));

        locked.Dispose();
        Assert.That(FileNames(), Is.EqualTo(["a.txt", "b.txt"]));
    }

    [Test]
    public void Apply_MissingSource_ThrowsAndRollsBack()
    {
        Touch("a.txt");

        Assert.Catch<IOException>(() =>
            Renamer.Apply([new FileRename("a.txt", "x.txt"), new FileRename("missing.txt", "y.txt")]));

        Assert.That(FileNames(), Is.EqualTo(["a.txt"]));
    }
}