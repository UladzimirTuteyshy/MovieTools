using MovieTools.Core.Files;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Files;

public class AtomicFileTests : TempDirTests
{
    [Test]
    public void Write_CreatesThenOverwritesAndLeavesNoTempFiles()
    {
        string path = PathOf("a.txt");

        AtomicFile.Write(path, "one");
        AtomicFile.Write(path, "two");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(File.ReadAllText(path), Is.EqualTo("two"));
            Assert.That(Directory.GetFiles(Dir), Has.Length.EqualTo(1));
        }
    }

    [Test]
    public void Replace_MissingFile_ThrowsAndLeavesNothing()
    {
        Assert.Throws<FileNotFoundException>(() => AtomicFile.Replace(PathOf("a.txt"), "text"));

        Assert.That(Directory.GetFiles(Dir), Is.Empty);
    }

    [Test]
    public void Write_TargetIsAFolder_ThrowsAndRemovesTheTempFile()
    {
        Directory.CreateDirectory(PathOf("a.txt"));

        Assert.Catch(() => AtomicFile.Write(PathOf("a.txt"), "text"));

        Assert.That(Directory.GetFiles(Dir), Is.Empty);
    }

    [Test]
    public void Create_ExistingFile_ThrowsAndKeepsIt()
    {
        string path = PathOf("a.txt");
        File.WriteAllText(path, "old");

        Assert.Throws<IOException>(() => AtomicFile.Create(path, temp => File.WriteAllText(temp, "new")));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(File.ReadAllText(path), Is.EqualTo("old"));
            Assert.That(Directory.GetFiles(Dir), Has.Length.EqualTo(1));
        }
    }
}