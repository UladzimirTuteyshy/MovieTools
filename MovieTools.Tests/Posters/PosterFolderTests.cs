using MovieTools.Core.Files;
using MovieTools.Core.Posters;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Posters;

public class PosterFolderTests : TempDirTests
{
    private PosterFolder Folder => new(Dir);

    [Test]
    public void Scan_ClassifiesFiles()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg", "0002-f_d.jpg", "c.jpg", "readme.txt");

        var scan = Folder.Scan();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Files, Has.Count.EqualTo(3));
            Assert.That(scan.Unnumbered, Is.EqualTo(["c.jpg"]));
            Assert.That(scan.DuplicateNumbers, Is.EqualTo([2]));
            Assert.That(scan.CanEdit, Is.False);
        }
    }

    [Test]
    public void Scan_OrdersFilesByNumberThenName()
    {
        Touch("0005-f_b.jpg", "0005-f_a.jpg", "0002-f_z.jpg");

        Assert.That(Folder.Scan().Files.Select(f => f.FileName),
            Is.EqualTo(["0002-f_z.jpg", "0005-f_a.jpg", "0005-f_b.jpg"]));
    }

    [Test]
    public void Reorder_RenamesFiles()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg");

        Folder.Reorder([new PosterPlacement(3, Placement.Before, 1)]);

        Assert.That(FileNames(), Is.EqualTo(["0001-f_c.jpg", "0002-f_a.jpg", "0003-f_b.jpg"]));
    }

    [Test]
    public void Reorder_ReturnsPerformedRenames()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg");

        var renames = Folder.Reorder([new PosterPlacement(3, Placement.Before, 1)]);

        Assert.That(renames, Is.EqualTo(
        [
            new FileRename("0003-f_c.jpg", "0001-f_c.jpg"),
            new FileRename("0001-f_a.jpg", "0002-f_a.jpg"),
            new FileRename("0002-f_b.jpg", "0003-f_b.jpg"),
        ]));
    }

    [Test]
    public void Reorder_BlockedWhenUnnumberedFileExists()
    {
        Touch("0001-f_a.jpg", "c.jpg");

        Assert.Throws<InvalidOperationException>(
            () => Folder.Reorder([new PosterPlacement(1, Placement.After, 2)]));
    }

    [Test]
    public void Reorder_BlockedWhenNumbersRepeat()
    {
        Touch("0001-f_a.jpg", "0001-f_b.jpg");

        Assert.Throws<InvalidOperationException>(
            () => Folder.Reorder([new PosterPlacement(1, Placement.After, 2)]));
    }

    [Test]
    public void Reorder_FailureMidway_RollsBackAlreadyRenamedFiles()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg");
        using var locked = new FileStream(PathOf("0002-f_b.jpg"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Catch<IOException>(() => Folder.Reorder([new PosterPlacement(3, Placement.Before, 1)]));

        locked.Dispose();
        Assert.That(FileNames(), Is.EqualTo(["0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg"]));
    }

    [Test]
    public void Normalize_NumbersEverythingInRow()
    {
        Touch("0001-f_a.jpg", "0004-f_b.jpg", "c.jpg");

        Folder.Apply(Folder.PlanNormalize());

        Assert.That(FileNames(), Is.EqualTo(["0001-f_a.jpg", "0002-f_b.jpg", "0003-c.jpg"]));
    }

    [Test]
    public void Normalize_RepeatedNumbers_OrdersByName()
    {
        Touch("0005-f_b.jpg", "0005-f_a.jpg", "0007-f_c.jpg");

        Folder.Apply(Folder.PlanNormalize());

        Assert.That(FileNames(), Is.EqualTo(["0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg"]));
    }

    [Test]
    public void Normalize_SameTailUnderDifferentNumbers_ShiftsDown()
    {
        Touch("0002-f_a.jpg", "0003-f_a.jpg");

        Folder.Apply(Folder.PlanNormalize());

        Assert.That(FileNames(), Is.EqualTo(["0001-f_a.jpg", "0002-f_a.jpg"]));
    }

    [Test]
    public void Apply_ExistingTarget_ThrowsAndChangesNothing()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg");

        Assert.Throws<IOException>(
            () => Folder.Apply([new FileRename("0001-f_a.jpg", "0002-f_b.jpg")]));

        Assert.That(FileNames(), Is.EqualTo(["0001-f_a.jpg", "0002-f_b.jpg"]));
    }
}