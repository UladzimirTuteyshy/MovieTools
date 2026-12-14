using MovieTools.Core.Posters;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Posters;

public class PosterSizeCacheTests : TempDirTests
{
    private PosterSizeCache NewCache() => new(PathOf("sizes.json"));

    private FileInfo MakeFile(string name, string content = "x")
    {
        string path = PathOf(name);
        File.WriteAllText(path, content);
        return new FileInfo(path);
    }

    [Test]
    public void Find_UnknownFile_IsNull()
    {
        var cache = NewCache();

        Assert.That(cache.Find(MakeFile("a.jpg")), Is.Null);
    }

    [Test]
    public void Find_AfterCommit_ReturnsStoredSize()
    {
        var cache = NewCache();
        var file = MakeFile("a.jpg");

        cache.Commit([(file, 100, 150)]);

        Assert.That(cache.Find(file), Is.EqualTo((100, 150)));
    }

    [Test]
    public void Find_FileWithOtherLength_IsNull()
    {
        var cache = NewCache();
        cache.Commit([(MakeFile("a.jpg"), 100, 150)]);

        var changed = MakeFile("a.jpg", "a much longer content");

        Assert.That(cache.Find(changed), Is.Null);
    }

    [Test]
    public void Find_FileWithOtherWriteTime_IsNull()
    {
        var cache = NewCache();
        var file = MakeFile("a.jpg");
        cache.Commit([(file, 100, 150)]);

        File.SetLastWriteTimeUtc(file.FullName, DateTime.UtcNow.AddMinutes(5));

        Assert.That(cache.Find(new FileInfo(file.FullName)), Is.Null);
    }

    [Test]
    public void Commit_IsRememberedBetweenRuns()
    {
        var file = MakeFile("a.jpg");
        NewCache().Commit([(file, 100, 150)]);

        Assert.That(NewCache().Find(new FileInfo(file.FullName)), Is.EqualTo((100, 150)));
    }

    [Test]
    public void Commit_ForgetsFilesThatWereNotSeen()
    {
        var kept = MakeFile("a.jpg");
        var gone = MakeFile("b.jpg");
        NewCache().Commit([(kept, 100, 150), (gone, 200, 300)]);

        NewCache().Commit([(kept, 100, 150)]);

        var reloaded = NewCache();
        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(reloaded.Find(kept), Is.EqualTo((100, 150)));
            Assert.That(reloaded.Find(gone), Is.Null);
        }
    }

    [Test]
    public void Find_BrokenCacheFile_IsIgnored()
    {
        File.WriteAllText(PathOf("sizes.json"), "not json");

        Assert.That(NewCache().Find(MakeFile("a.jpg")), Is.Null);
    }
}