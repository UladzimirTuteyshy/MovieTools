using MovieTools.Core;
using NUnit.Framework;
using Path = System.IO.Path;

namespace MovieTools.Tests;

public class PosterFolderTests
{
    private string _dir = "";

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "MovieTools_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_dir, true);

    private void Touch(params string[] names)
    {
        foreach (var n in names)
            File.WriteAllBytes(Path.Combine(_dir, n), []);
    }

    private string[] Names() =>
        [.. Directory.GetFiles(_dir).Select(p => Path.GetFileName(p)!).Order(StringComparer.Ordinal)];

    [Test]
    public void Scan_ClassifiesFiles()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg", "0002-f_d.jpg", "c.jpg", "readme.txt");

        var scan = new PosterFolder(_dir).Scan();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Files, Has.Count.EqualTo(3));
            Assert.That(scan.Unnumbered, Is.EqualTo(["c.jpg"]));
            Assert.That(scan.DuplicateNumbers, Is.EqualTo([2]));
            Assert.That(scan.CanEdit, Is.False);
        }
    }

    [Test]
    public void Reorder_RenamesFiles()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg");

        new PosterFolder(_dir).Reorder([new PosterPlacement(3, Placement.Before, 1)]);

        Assert.That(Names(), Is.EqualTo(["0001-f_c.jpg", "0002-f_a.jpg", "0003-f_b.jpg"]));
    }

    [Test]
    public void Normalize_NumbersEverythingInRow()
    {
        Touch("0001-f_a.jpg", "0004-f_b.jpg", "c.jpg");
        var folder = new PosterFolder(_dir);

        folder.Apply(folder.PlanNormalize());

        Assert.That(Names(), Is.EqualTo(["0001-f_a.jpg", "0002-f_b.jpg", "0003-c.jpg"]));
    }

    [Test]
    public void Reorder_BlockedWhenUnnumberedFileExists()
    {
        Touch("0001-f_a.jpg", "c.jpg");

        Assert.Throws<InvalidOperationException>(
            () => new PosterFolder(_dir).Reorder([new PosterPlacement(1, Placement.After, 2)]));
    }

    [Test]
    public void Reorder_FailureMidway_RollsBackAlreadyRenamedFiles()
    {
        Touch("0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg");

        // 0002-f_b.jpg переименовывается последним; пока файл занят, этот шаг упадёт
        using var locked = new FileStream(
            Path.Combine(_dir, "0002-f_b.jpg"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Catch<IOException>(() => new PosterFolder(_dir).Reorder([new PosterPlacement(3, Placement.Before, 1)]));

        locked.Dispose();
        Assert.That(Names(), Is.EqualTo(["0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg"]));
    }

    [Test]
    public void Normalize_RepeatedNumbers_OrdersByName()
    {
        Touch("0005-f_b.jpg", "0005-f_a.jpg", "0007-f_c.jpg");
        var folder = new PosterFolder(_dir);

        folder.Apply(folder.PlanNormalize());

        Assert.That(Names(), Is.EqualTo(["0001-f_a.jpg", "0002-f_b.jpg", "0003-f_c.jpg"]));
    }

    [Test]
    public void Reorder_BlockedWhenNumbersRepeat()
    {
        Touch("0001-f_a.jpg", "0001-f_b.jpg");

        Assert.Throws<InvalidOperationException>(
            () => new PosterFolder(_dir).Reorder([new PosterPlacement(1, Placement.After, 2)]));
    }
}