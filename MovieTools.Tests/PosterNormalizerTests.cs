using System.Drawing;
using System.Drawing.Imaging;
using MovieTools.Core;
using NUnit.Framework;
using Image = System.Drawing.Image;
using Path = System.IO.Path;

namespace MovieTools.Tests;

public class PosterNormalizerTests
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

    private (int W, int H) SizeOf(string name)
    {
        using var img = Image.FromFile(Path.Combine(_dir, name));
        return (img.Width, img.Height);
    }

    private string[] Names() =>
        [.. Directory.GetFiles(_dir).Select(p => Path.GetFileName(p)!).Order(StringComparer.Ordinal)];

    [Test]
    public void Inspect_CountsResizeAndRenumber()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        MakeJpg("0003-b.jpg", 50, 60);
        MakeJpg("cover.jpg", 100, 150);

        var status = new PosterNormalizer(_dir).Inspect(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(status.ToResize, Is.EqualTo(1));
            Assert.That(status.ToRenumber, Is.EqualTo(2));
            Assert.That(status.NeedsFix, Is.True);
        }
    }

    [Test]
    public void Run_FixesSizeAndNumbering()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        MakeJpg("0003-b.jpg", 50, 60);
        MakeJpg("cover.jpg", 100, 150);

        var result = new PosterNormalizer(_dir).Run(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Names(), Is.EqualTo(new[] { "0001-a.jpg", "0002-b.jpg", "0003-cover.jpg" }));
            Assert.That(SizeOf("0002-b.jpg"), Is.EqualTo((100, 150)));
            Assert.That(result.ResizedLines, Has.Count.EqualTo(1));
            Assert.That(result.Renames.Renames, Has.Count.EqualTo(2));
            Assert.That(new PosterNormalizer(_dir).Inspect(Target).NeedsFix, Is.False);
        }
    }

    [Test]
    public void Run_NothingToFix_ChangesNothing()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        MakeJpg("0002-b.jpg", 100, 150);
        var before = File.ReadAllBytes(Path.Combine(_dir, "0001-a.jpg"));

        var result = new PosterNormalizer(_dir).Run(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ResizedLines, Is.Empty);
            Assert.That(result.Renames.Renames, Is.Empty);
            Assert.That(File.ReadAllBytes(Path.Combine(_dir, "0001-a.jpg")), Is.EqualTo(before));
        }
    }

    [Test]
    public void BrokenJpg_IsReportedButDoesNotNeedFix()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        File.WriteAllText(Path.Combine(_dir, "0002-bad.jpg"), "not an image");

        var status = new PosterNormalizer(_dir).Inspect(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(status.Unreadable, Is.EqualTo(1));
            Assert.That(status.NeedsFix, Is.False);
        }
    }

    [Test]
    public void Run_RenameFailsAfterResize_RestoresNamesButKeepsResize()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        MakeJpg("0003-b.jpg", 50, 60);
        MakeJpg("cover.jpg", 100, 150);

        // cover.jpg получает номер последним; пока файл занят, переименование упадёт
        using var locked = new FileStream(
            Path.Combine(_dir, "cover.jpg"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Catch<IOException>(() => new PosterNormalizer(_dir).Run(Target));

        locked.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Names(), Is.EqualTo(new[] { "0001-a.jpg", "0003-b.jpg", "cover.jpg" }));
            Assert.That(SizeOf("0003-b.jpg"), Is.EqualTo((100, 150))); // ресайз откатить нельзя
        }
    }
}