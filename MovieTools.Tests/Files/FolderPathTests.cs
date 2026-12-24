using MovieTools.Core.Files;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Files;

public class FolderPathTests : TempDirTests
{
    [TestCase(@"C:\Data\Posters", @"C:\Data\Posters\a.jpg")]
    [TestCase(@"C:\Data\Posters\", @"C:\Data\Posters\a.jpg")]
    [TestCase(@"c:\data\POSTERS", @"C:\Data\Posters\a.jpg")]
    [TestCase(@"D:\", @"D:\a.jpg")]
    public void Contains_FileInTheFolder_IsTrue(string folder, string path) =>
        Assert.That(FolderPath.Contains(folder, path), Is.True);

    [TestCase(@"C:\Data\Posters", @"C:\Data\Other\a.jpg")]
    [TestCase(@"C:\Data\Posters", @"C:\Data\Posters\Sub\a.jpg")]
    [TestCase(@"D:\", @"D:\Sub\a.jpg")]
    public void Contains_FileElsewhere_IsFalse(string folder, string path) =>
        Assert.That(FolderPath.Contains(folder, path), Is.False);

    [Test]
    public void Same_IgnoresCaseAndTrailingSeparator() =>
        Assert.That(FolderPath.Same(@"C:\Data\Music\", @"c:\data\MUSIC"), Is.True);

    [Test]
    public void ListFileNames_ReturnsFilesWithoutFolders()
    {
        File.WriteAllText(PathOf("a.txt"), "");
        Directory.CreateDirectory(PathOf("Sub"));

        Assert.That(FolderPath.ListFileNames(Dir), Is.EqualTo(["a.txt"]));
    }
}