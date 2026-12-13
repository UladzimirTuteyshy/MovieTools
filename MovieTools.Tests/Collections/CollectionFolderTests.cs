using System.Text;
using MovieTools.Core.Collections;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Collections;

public class CollectionFolderTests : TempDirTests
{
    private CollectionFolder Folder => new(Dir, ".md");

    [Test]
    public void Scan_SplitsIdsIntoMissingAndOrphans()
    {
        Touch("f_A.md", "f_X.md");

        var scan = Folder.Scan(["f_A", "f_B"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Missing, Is.EqualTo(["f_B"]));
            Assert.That(scan.Orphans, Is.EqualTo(["f_X"]));
        }
    }

    [Test]
    public void Scan_IgnoresCaseOfIdsAndExtension()
    {
        Touch("F_A.MD");

        var scan = Folder.Scan(["f_a"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Missing, Is.Empty);
            Assert.That(scan.Orphans, Is.Empty);
        }
    }

    [Test]
    public void Scan_IgnoresFilesWithOtherExtensions()
    {
        Touch("f_A.txt", "f_B.md.bak");

        var scan = Folder.Scan(["f_A"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Missing, Is.EqualTo(["f_A"]));
            Assert.That(scan.Orphans, Is.Empty);
        }
    }

    [Test]
    public void Scan_SortsAndDeduplicatesIds() =>
        Assert.That(Folder.Scan(["f_B", "f_A", "f_B"]).Missing, Is.EqualTo(["f_A", "f_B"]));

    [Test]
    public void Scan_FolderDoesNotExist_Throws() =>
        Assert.Throws<DirectoryNotFoundException>(() => new CollectionFolder(PathOf("nope"), ".md").Scan(["f_A"]));

    [Test]
    public void Create_WritesFilesWithContentAndReturnsIds()
    {
        var created = Folder.Create(["f_A", "f_B"], "Привет");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(created, Is.EqualTo(["f_A", "f_B"]));
            Assert.That(FileNames(), Is.EqualTo(["f_A.md", "f_B.md"]));
            Assert.That(File.ReadAllBytes(PathOf("f_A.md")), Is.EqualTo(new UTF8Encoding(false).GetBytes("Привет")));
        }
    }

    [Test]
    public void Create_DuplicateIds_CreatesEachFileOnce()
    {
        var created = Folder.Create(["f_A", "F_A"], "x");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(created, Is.EqualTo(["f_A"]));
            Assert.That(FileNames(), Is.EqualTo(["f_A.md"]));
        }
    }

    [Test]
    public void Create_NoIds_CreatesNothing()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Folder.Create([], "x"), Is.Empty);
            Assert.That(FileNames(), Is.Empty);
        }
    }

    [Test]
    public void Create_ExistingFile_ThrowsAndChangesNothing()
    {
        Touch("f_A.md");

        Assert.Throws<IOException>(() => Folder.Create(["f_B", "f_A"], "x"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(), Is.EqualTo(["f_A.md"]));
            Assert.That(File.ReadAllBytes(PathOf("f_A.md")), Is.Empty);
        }
    }

    [Test]
    public void Create_InvalidFileName_ThrowsAndCreatesNothing()
    {
        Assert.Throws<ArgumentException>(() => Folder.Create(["f_A", "bad:name"], "x"));

        Assert.That(FileNames(), Is.Empty);
    }

    [Test]
    public void Create_FailureMidway_RemovesAlreadyCreatedFiles()
    {
        Directory.CreateDirectory(PathOf("f_B.md"));

        Assert.Catch<Exception>(() => Folder.Create(["f_A", "f_B"], "x"));

        Assert.That(FileNames(), Is.Empty);
    }
}