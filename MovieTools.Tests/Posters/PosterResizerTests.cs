using System.Drawing;
using System.Drawing.Imaging;
using MovieTools.Core.Posters;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Posters;

public class PosterResizerTests : ImageTempDirTests
{
    private static readonly PosterSize Target = new(100, 150);

    private PosterResizer Resizer => new(Dir);

    [Test]
    public void Scan_FindsOnlyMismatched()
    {
        MakeJpg("0001-ok.jpg", 100, 150);
        MakeJpg("0002-small.jpg", 50, 60);
        MakeJpg("0003-big.jpg", 300, 400);

        var scan = Resizer.Scan(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Mismatched.Select(c => c.FileName), Is.EqualTo(["0002-small.jpg", "0003-big.jpg"]));
            Assert.That(scan.Unreadable, Is.Empty);
        }
    }

    [Test]
    public void Scan_ReportsActualSize()
    {
        MakeJpg("0001-small.jpg", 50, 60);

        Assert.That(Resizer.Scan(Target).Mismatched, Is.EqualTo([new ResizeCandidate("0001-small.jpg", 50, 60)]));
    }

    [Test]
    public void Scan_AcceptsUppercaseExtension()
    {
        MakeJpg("0001-a.JPG", 50, 60);

        Assert.That(Resizer.Scan(Target).Mismatched, Has.Count.EqualTo(1));
    }

    [Test]
    public void Scan_IgnoresOtherExtensions()
    {
        Touch("readme.txt", "0001-a.png");

        var scan = Resizer.Scan(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Mismatched, Is.Empty);
            Assert.That(scan.Unreadable, Is.Empty);
        }
    }

    [Test]
    public void Scan_BrokenFile_GoesToUnreadable()
    {
        MakeJpg("0001-ok.jpg", 100, 150);
        File.WriteAllText(PathOf("0002-broken.jpg"), "not an image");

        var scan = Resizer.Scan(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Mismatched, Is.Empty);
            Assert.That(scan.Unreadable, Is.EqualTo(["0002-broken.jpg"]));
        }
    }

    [Test]
    public void Resize_ChangesOnlyMismatchedFiles()
    {
        MakeJpg("0001-ok.jpg", 100, 150);
        MakeJpg("0002-small.jpg", 50, 60);
        var okBytes = File.ReadAllBytes(PathOf("0001-ok.jpg"));

        int done = Resizer.Resize(Resizer.Scan(Target).Mismatched, Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(done, Is.EqualTo(1));
            Assert.That(SizeOf("0002-small.jpg"), Is.EqualTo((100, 150)));
            Assert.That(File.ReadAllBytes(PathOf("0001-ok.jpg")), Is.EqualTo(okBytes));
            Assert.That(Resizer.Scan(Target).Mismatched, Is.Empty);
        }
    }

    [Test]
    public void Resize_LeavesNoTempFiles()
    {
        MakeJpg("0001-small.jpg", 50, 60);

        Resizer.Resize(Resizer.Scan(Target).Mismatched, Target);

        Assert.That(FileNames(), Is.EqualTo(["0001-small.jpg"]));
    }

    [Test]
    public void Resize_NonStandardProportions_StretchesWithoutCropping()
    {
        using (var bitmap = new Bitmap(300, 300))
        {
            for (int x = 0; x < 300; x++)
                for (int y = 0; y < 300; y++)
                    bitmap.SetPixel(x, y, x < 15 || y < 15 ? Color.Black : Color.White);

            bitmap.Save(PathOf("0001-square.jpg"), ImageFormat.Jpeg);
        }

        Resizer.Resize(Resizer.Scan(Target).Mismatched, Target);

        using var result = new Bitmap(PathOf("0001-square.jpg"));
        using (Assert.EnterMultipleScope())
        {
            Assert.That((result.Width, result.Height), Is.EqualTo((100, 150)));
            Assert.That(result.GetPixel(1, 75).R, Is.LessThan(100));
            Assert.That(result.GetPixel(50, 1).R, Is.LessThan(100));
            Assert.That(result.GetPixel(60, 100).R, Is.GreaterThan(200));
        }
    }

    [Test]
    public void Resize_BrokenFile_ThrowsWithFileNameAndLeavesNothingBehind()
    {
        File.WriteAllText(PathOf("0001-bad.jpg"), "not an image");

        var ex = Assert.Throws<IOException>(
            () => Resizer.Resize([new ResizeCandidate("0001-bad.jpg", 1, 1)], Target));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ex.Message, Does.StartWith("0001-bad.jpg:"));
            Assert.That(FileNames(), Is.EqualTo(["0001-bad.jpg"]));
        }
    }

    [Test]
    public void Resize_TransparentImage_GetsWhiteBackground()
    {
        using (var bitmap = new Bitmap(50, 60))
            bitmap.Save(PathOf("0001-clear.jpg"), ImageFormat.Png);

        Resizer.Resize(Resizer.Scan(Target).Mismatched, Target);

        using var result = new Bitmap(PathOf("0001-clear.jpg"));
        var pixel = result.GetPixel(50, 75);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(pixel.R, Is.GreaterThan(250));
            Assert.That(pixel.G, Is.GreaterThan(250));
            Assert.That(pixel.B, Is.GreaterThan(250));
        }
    }
}