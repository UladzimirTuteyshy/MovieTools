using MovieTools.Core.Collections;

namespace MovieTools.Tests.Collections;

public class CollectionNamingTests
{
    [TestCase("f_A_2000.md", "f_A_2000", ".md")]
    [TestCase("F_A.MD", "F_A", ".MD")]
    [TestCase("0001-f_A.md", "0001-f_A", ".md")]
    public void Quotes_HaveNoPrefix(string name, string id, string extension) =>
        Assert.That(CollectionNaming.Quotes.Split(name), Is.EqualTo(new NamedFile("", id, extension)));

    [Test]
    public void Playlists_UseM3u8Extension() =>
        Assert.That(CollectionNaming.Playlists.Split("f_A.m3u8"), Is.EqualTo(new NamedFile("", "f_A", ".m3u8")));

    [TestCase("0001-f_A_2000.jpg", "0001-", "f_A_2000", ".jpg")]
    [TestCase("0007-f_A.JPG", "0007-", "f_A", ".JPG")]
    [TestCase("f_A_2000.jpg", "", "f_A_2000", ".jpg")]
    [TestCase("0000-f_A.jpg", "", "0000-f_A", ".jpg")]
    public void Posters_KeepNumberAsPrefix(string name, string prefix, string id, string extension) =>
        Assert.That(CollectionNaming.Posters.Split(name), Is.EqualTo(new NamedFile(prefix, id, extension)));

    [TestCase("")]
    [TestCase("readme.txt")]
    [TestCase("f_A.jpg.bak")]
    public void OtherFiles_AreNotSplit(string name) =>
        Assert.That(CollectionNaming.Posters.Split(name), Is.Null);

    [Test]
    public void Name_JoinsPartsBack() =>
        Assert.That(new NamedFile("0001-", "f_A", ".jpg").Name, Is.EqualTo("0001-f_A.jpg"));
}