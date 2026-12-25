using MovieTools.Core.Files;
using MovieTools.Core.Settings;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Files;

public class PathStampTests : TempDirTests
{
    [Test]
    public void Of_ChangesWhenTheFileIsWritten()
    {
        Touch("a.txt");
        string before = PathStamp.Of(PathOf("a.txt"));

        File.SetLastWriteTimeUtc(PathOf("a.txt"), DateTime.UtcNow.AddHours(1));

        Assert.That(PathStamp.Of(PathOf("a.txt")), Is.Not.EqualTo(before));
    }

    [Test]
    public void OfCollections_CoversTheLogAndTheThreeFolders()
    {
        var settings = new AppSettings
        {
            MovieLogPath = PathOf("log.xlsx"),
            PostersFolder = PathOf("P"),
            QuotesFolder = PathOf("Q"),
            PlaylistsFolder = PathOf("L")
        };

        Assert.That(PathStamp.OfCollections(settings),
            Is.EqualTo(PathStamp.Of(PathOf("log.xlsx"), PathOf("P"), PathOf("Q"), PathOf("L"))));
    }
}