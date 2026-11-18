using MovieTools.Core;
using NUnit.Framework;
using System.Drawing;
using System.Drawing.Imaging;
using Image = System.Drawing.Image;
using Path = System.IO.Path;

namespace MovieTools.Tests;

public class PosterResizerTests
{
    private static readonly PosterSize Target = new(100, 150);
    private string _dir = "";

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "MovieTools_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_dir, true);

    private void MakeJpg(string name, int w, int h)
    {
        using var bmp = new Bitmap(w, h);
        using (var g = Graphics.FromImage(bmp))
            g.Clear(Color.SteelBlue);
        bmp.Save(Path.Combine(_dir, name), ImageFormat.Jpeg);
    }

    private static (int W, int H) SizeOf(string path)
    {
        using var img = Image.FromFile(path);
        return (img.Width, img.Height);
    }

    [Test]
    public void Scan_FindsOnlyMismatched()
    {
        MakeJpg("0001-ok.jpg", 100, 150);
        MakeJpg("0002-small.jpg", 50, 60);
        MakeJpg("0003-big.jpg", 300, 400);

        var scan = new PosterResizer(_dir).Scan(Target);

        Assert.That(scan.Mismatched.Select(c => c.FileName),
            Is.EqualTo(new[] { "0002-small.jpg", "0003-big.jpg" }));
        Assert.That(scan.Unreadable, Is.Empty);
    }

    [Test]
    public void Scan_BrokenFile_GoesToUnreadable()
    {
        MakeJpg("0001-ok.jpg", 100, 150);
        File.WriteAllText(Path.Combine(_dir, "0002-broken.jpg"), "not an image");

        var scan = new PosterResizer(_dir).Scan(Target);

        Assert.That(scan.Mismatched, Is.Empty);
        Assert.That(scan.Unreadable, Is.EqualTo(new[] { "0002-broken.jpg" }));
    }

    [Test]
    public void Resize_ChangesOnlyMismatchedFiles()
    {
        MakeJpg("0001-ok.jpg", 100, 150);
        MakeJpg("0002-small.jpg", 50, 60);
        var okBytes = File.ReadAllBytes(Path.Combine(_dir, "0001-ok.jpg"));
        var resizer = new PosterResizer(_dir);

        int done = resizer.Resize(resizer.Scan(Target).Mismatched, Target);

        Assert.That(done, Is.EqualTo(1));
        Assert.That(SizeOf(Path.Combine(_dir, "0002-small.jpg")), Is.EqualTo((100, 150)));
        Assert.That(File.ReadAllBytes(Path.Combine(_dir, "0001-ok.jpg")), Is.EqualTo(okBytes));
        Assert.That(resizer.Scan(Target).Mismatched, Is.Empty);
    }

    [Test]
    public void Resize_LeavesNoTempFiles()
    {
        MakeJpg("0001-small.jpg", 50, 60);
        var resizer = new PosterResizer(_dir);

        resizer.Resize(resizer.Scan(Target).Mismatched, Target);

        Assert.That(Directory.GetFiles(_dir).Select(p => Path.GetFileName(p)),
            Is.EqualTo(new[] { "0001-small.jpg" }));
    }

    [Test]
    public void Resize_NonStandardProportions_StretchesWithoutCropping()
    {
        // квадратная картинка с чёрными полосами у левого и верхнего краёв
        using (var bmp = new Bitmap(300, 300))
        {
            for (int x = 0; x < 300; x++)
                for (int y = 0; y < 300; y++)
                    bmp.SetPixel(x, y, x < 15 || y < 15 ? Color.Black : Color.White);

            bmp.Save(Path.Combine(_dir, "0001-square.jpg"), ImageFormat.Jpeg);
        }

        var resizer = new PosterResizer(_dir);
        resizer.Resize(resizer.Scan(Target).Mismatched, Target);

        using var result = new Bitmap(Path.Combine(_dir, "0001-square.jpg"));
        Assert.That((result.Width, result.Height), Is.EqualTo((100, 150)));
        Assert.That(result.GetPixel(1, 75).R, Is.LessThan(100));       // левая полоса на месте
        Assert.That(result.GetPixel(50, 1).R, Is.LessThan(100));       // верхняя полоса на месте
        Assert.That(result.GetPixel(60, 100).R, Is.GreaterThan(200));  // середина осталась белой
    }

    [Test]
    public void Scan_InvalidSize_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new PosterResizer(_dir).Scan(new PosterSize(0, 150)));
}

public class OperationLogTests
{
    private static string NewDir() =>
        Path.Combine(Path.GetTempPath(), "MovieTools_" + Guid.NewGuid().ToString("N"));

    [Test]
    public void Append_KeepsPreviousRecords()
    {
        var dir = NewDir();
        var path = Path.Combine(dir, "poster_log.txt");
        try
        {
            var log = new OperationLog(path);
            log.Append("Применить", ["0007-f_a.jpg → 0003-f_a.jpg"]);
            log.Append("Ресайз", ["0001-f_b.jpg: 50×60 → 100×150"]);

            var text = File.ReadAllText(path);
            Assert.That(text, Does.Contain("Применить").And.Contain("0007-f_a.jpg → 0003-f_a.jpg"));
            Assert.That(text, Does.Contain("Ресайз").And.Contain("50×60"));
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }
    }

    [Test]
    public void Append_EmptyList_WritesNothing()
    {
        var dir = NewDir();
        var path = Path.Combine(dir, "poster_log.txt");

        new OperationLog(path).Append("Пусто", []);

        Assert.That(File.Exists(path), Is.False);
    }
}