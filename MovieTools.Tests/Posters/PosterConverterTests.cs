using MovieTools.Core.Posters;
using MovieTools.Tests.Support;
using System.Drawing;
using System.Drawing.Imaging;

namespace MovieTools.Tests.Posters;

public class PosterConverterTests : TempDirTests
{
    private static List<string> Names(params ReadOnlySpan<string> names) => [.. names];

    private void MakeImage(string name, ImageFormat format, Color color)
    {
        using var bitmap = new Bitmap(20, 30);
        using (var graphics = Graphics.FromImage(bitmap))
            graphics.Clear(color);

        bitmap.Save(PathOf(name), format);
    }

    private int RunConverter()
    {
        var converter = new PosterConverter(Dir);
        return converter.Run(converter.Scan());
    }

    [Test]
    public void Run_PngBecomesJpgAndOriginalIsRemoved()
    {
        MakeImage("a.png", ImageFormat.Png, Color.Red);

        int converted = RunConverter();

        using var image = Image.FromFile(PathOf("a.jpg"));
        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(converted, Is.EqualTo(1));
            Assert.That(FileNames(), Is.EqualTo(Names("a.jpg")));
            Assert.That(image.RawFormat.Guid, Is.EqualTo(ImageFormat.Jpeg.Guid));
            Assert.That((image.Width, image.Height), Is.EqualTo((20, 30)));
        }
    }

    [Test]
    public void Run_RealJpegWithJpegExtension_IsRenamedWithoutReencoding()
    {
        MakeImage("a.jpeg", ImageFormat.Jpeg, Color.Red);
        byte[] before = File.ReadAllBytes(PathOf("a.jpeg"));

        RunConverter();

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(), Is.EqualTo(Names("a.jpg")));
            Assert.That(File.ReadAllBytes(PathOf("a.jpg")), Is.EqualTo(before));
        }
    }

    [Test]
    public void Run_TransparentPng_GetsWhiteBackground()
    {
        MakeImage("a.png", ImageFormat.Png, Color.Transparent);

        RunConverter();

        using var image = new Bitmap(PathOf("a.jpg"));
        Assert.That(image.GetPixel(0, 0).R, Is.GreaterThan(240));
    }

    [Test]
    public void Run_TargetNameTaken_SkipsTheFileAndKeepsBoth()
    {
        MakeImage("a.png", ImageFormat.Png, Color.Red);
        Touch("a.jpg");

        var converter = new PosterConverter(Dir);
        var scan = converter.Scan();
        int converted = converter.Run(scan);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.NameTaken, Is.EqualTo(Names("a.png")));
            Assert.That(converted, Is.Zero);
            Assert.That(FileNames(), Is.EqualTo(Names("a.jpg", "a.png")));
        }
    }

    [Test]
    public void Scan_TwoFilesForOneTarget_OnlyTheFirstIsConverted()
    {
        MakeImage("a.bmp", ImageFormat.Bmp, Color.Red);
        MakeImage("a.png", ImageFormat.Png, Color.Red);

        var scan = new PosterConverter(Dir).Scan();

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Files, Is.EqualTo(Names("a.bmp")));
            Assert.That(scan.NameTaken, Is.EqualTo(Names("a.png")));
        }
    }

    [Test]
    public void Scan_IgnoresJpgsFoldersAndOtherFiles()
    {
        MakeImage("keep.jpg", ImageFormat.Jpeg, Color.Red);
        Touch("note.docx", "page.html", "text.txt", "photo.webp");
        Directory.CreateDirectory(PathOf("folder.png"));

        var scan = new PosterConverter(Dir).Scan();

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Files, Is.Empty);
            Assert.That(scan.NameTaken, Is.Empty);
            Assert.That(scan.Unreadable, Is.Empty);
        }
    }

    [Test]
    public void Scan_BrokenImage_IsReportedAsUnreadable()
    {
        File.WriteAllText(PathOf("broken.png"), "not an image");

        var scan = new PosterConverter(Dir).Scan();

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Unreadable, Is.EqualTo(Names("broken.png")));
            Assert.That(scan.Files, Is.Empty);
        }
    }

    [Test]
    public void Run_FailureMidway_RemovesCreatedFilesAndKeepsOriginals()
    {
        MakeImage("a.png", ImageFormat.Png, Color.Red);
        MakeImage("b.png", ImageFormat.Png, Color.Red);
        var converter = new PosterConverter(Dir);
        var scan = converter.Scan();
        using var locked = new FileStream(PathOf("b.png"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Throws<IOException>(() => converter.Run(scan));

        Assert.That(FileNames(), Is.EqualTo(Names("a.png", "b.png")));
    }
}