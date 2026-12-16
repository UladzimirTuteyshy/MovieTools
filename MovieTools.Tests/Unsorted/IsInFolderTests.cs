using MovieTools.Core.Unsorted;

namespace MovieTools.Tests.Unsorted;

public class IsInFolderTests
{
    [TestCase(@"C:\Data\Posters", @"C:\Data\Posters\a.jpg")]
    [TestCase(@"C:\Data\Posters\", @"C:\Data\Posters\a.jpg")]
    [TestCase(@"c:\data\POSTERS", @"C:\Data\Posters\a.jpg")]
    [TestCase(@"D:\", @"D:\a.jpg")]
    public void IsInFolder_FileInTheFolder_IsTrue(string folder, string path) =>
        Assert.That(UnsortedService.IsInFolder(folder, path), Is.True);

    [TestCase(@"C:\Data\Posters", @"C:\Data\Other\a.jpg")]
    [TestCase(@"C:\Data\Posters", @"C:\Data\Posters\Sub\a.jpg")]
    [TestCase(@"D:\", @"D:\Sub\a.jpg")]
    public void IsInFolder_FileElsewhere_IsFalse(string folder, string path) =>
        Assert.That(UnsortedService.IsInFolder(folder, path), Is.False);
}