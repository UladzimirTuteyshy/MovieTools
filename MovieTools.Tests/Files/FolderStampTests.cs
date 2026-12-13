using MovieTools.Core.Files;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Files;

public class FolderStampTests : TempDirTests
{
    [Test]
    public void Of_MissingFolder_IsEmpty() =>
        Assert.That(FolderStamp.Of(PathOf("nothing")), Is.Empty);

    [Test]
    public void Of_UnchangedFolder_GivesSameStamp()
    {
        Touch("a.jpg");

        string first = FolderStamp.Of(Dir);
        string second = FolderStamp.Of(Dir);

        Assert.That(second, Is.EqualTo(first));
    }

    [Test]
    public void Of_AddedFile_ChangesStamp()
    {
        Touch("a.jpg");
        string before = FolderStamp.Of(Dir);

        Touch("b.jpg");

        Assert.That(FolderStamp.Of(Dir), Is.Not.EqualTo(before));
    }

    [Test]
    public void Of_RemovedFile_ChangesStamp()
    {
        Touch("a.jpg", "b.jpg");
        string before = FolderStamp.Of(Dir);

        File.Delete(PathOf("b.jpg"));

        Assert.That(FolderStamp.Of(Dir), Is.Not.EqualTo(before));
    }

    [Test]
    public void Of_ChangedFileSize_ChangesStamp()
    {
        Touch("a.jpg");
        string before = FolderStamp.Of(Dir);

        File.WriteAllText(PathOf("a.jpg"), "abc");

        Assert.That(FolderStamp.Of(Dir), Is.Not.EqualTo(before));
    }

    [Test]
    public void Of_NewerFolderTime_ChangesStamp()
    {
        Touch("a.jpg");
        string before = FolderStamp.Of(Dir);

        Directory.SetLastWriteTimeUtc(Dir, DateTime.UtcNow.AddHours(1));

        Assert.That(FolderStamp.Of(Dir), Is.Not.EqualTo(before));
    }
}