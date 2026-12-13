using MovieTools.Core.Posters;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Posters;

public class PosterNormalizerTests : ImageTempDirTests
{
    private static readonly PosterSize Target = new(100, 150);

    private PosterNormalizer Normalizer => new(Dir);

    [Test]
    public void Inspect_CountsResizeAndRenumber()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        MakeJpg("0003-b.jpg", 50, 60);
        MakeJpg("cover.jpg", 100, 150);

        var status = Normalizer.Inspect(Target);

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

        var result = Normalizer.Run(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(), Is.EqualTo(["0001-a.jpg", "0002-b.jpg", "0003-cover.jpg"]));
            Assert.That(SizeOf("0002-b.jpg"), Is.EqualTo((100, 150)));
            Assert.That(result.ResizedLines, Is.EqualTo(["0003-b.jpg: 50×60 → 100×150"]));
            Assert.That(result.Renames, Has.Count.EqualTo(2));
            Assert.That(Normalizer.Inspect(Target).NeedsFix, Is.False);
        }
    }

    [Test]
    public void Run_NothingToFix_ChangesNothing()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        MakeJpg("0002-b.jpg", 100, 150);
        var before = File.ReadAllBytes(PathOf("0001-a.jpg"));

        var result = Normalizer.Run(Target);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ResizedLines, Is.Empty);
            Assert.That(result.Renames, Is.Empty);
            Assert.That(File.ReadAllBytes(PathOf("0001-a.jpg")), Is.EqualTo(before));
        }
    }

    [Test]
    public void BrokenJpg_IsReportedButDoesNotNeedFix()
    {
        MakeJpg("0001-a.jpg", 100, 150);
        File.WriteAllText(PathOf("0002-bad.jpg"), "not an image");

        var status = Normalizer.Inspect(Target);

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
        using var locked = new FileStream(PathOf("cover.jpg"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Catch<IOException>(() => Normalizer.Run(Target));

        locked.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(), Is.EqualTo(["0001-a.jpg", "0003-b.jpg", "cover.jpg"]));
            Assert.That(SizeOf("0003-b.jpg"), Is.EqualTo((100, 150)));
        }
    }
}