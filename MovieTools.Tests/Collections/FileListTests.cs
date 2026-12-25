using MovieTools.Core.Collections;

namespace MovieTools.Tests.Collections;

public class FileListTests
{
    private static readonly FileEntry[] Entries =
    [
        new("f_Big_Fish_2003", 1, ["a"]),
        new("f_Alien_1979", 3, ["a", "B", "c"]),
        new("s_Bad_2000", -1, [])
    ];

    [TestCase(false, false, "f_Alien_1979|f_Big_Fish_2003|s_Bad_2000")]
    [TestCase(false, true, "s_Bad_2000|f_Big_Fish_2003|f_Alien_1979")]
    [TestCase(true, false, "s_Bad_2000|f_Big_Fish_2003|f_Alien_1979")]
    [TestCase(true, true, "f_Alien_1979|f_Big_Fish_2003|s_Bad_2000")]
    public void Arrange_Sorts(bool byCount, bool descending, string expected)
    {
        var view = FileList.Arrange(Entries, "", byCount, descending);

        Assert.That(string.Join('|', view.Select(entry => entry.Id)), Is.EqualTo(expected));
    }

    [Test]
    public void Arrange_Search_TreatsSpacesAsUnderscoresAndIgnoresCase()
    {
        var view = FileList.Arrange(Entries, " BIG fish ", byCount: false, descending: false);

        Assert.That(view.Select(entry => entry.Id), Is.EqualTo(["f_Big_Fish_2003"]));
    }

    [Test]
    public void Count_SkipsUnreadableAndRepeatedItems()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileList.CountItems(Entries), Is.EqualTo(4));
            Assert.That(FileList.CountDistinctItems(Entries), Is.EqualTo(3));
        }
    }
}