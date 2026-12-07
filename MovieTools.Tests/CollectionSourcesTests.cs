using MovieTools.Core;

namespace MovieTools.Tests;

public class CollectionSourcesTests
{
    [Test]
    public void From_BuildsThreeSourcesFromSettings()
    {
        var settings = new AppSettings
        {
            PostersFolder = @"D:\P",
            QuotesFolder = @"D:\Q",
            SoundtracksFolder = @"D:\S"
        };

        Assert.That(CollectionSources.From(settings), Is.EqualTo(
        [
            new CollectionSource("Posters", @"D:\P", CollectionNaming.Posters),
            new CollectionSource("Quotes", @"D:\Q", CollectionNaming.Quotes),
            new CollectionSource("Soundtracks", @"D:\S", CollectionNaming.Playlists),
        ]));
    }
}