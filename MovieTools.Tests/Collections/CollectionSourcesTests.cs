using MovieTools.Core.Collections;
using MovieTools.Core.Settings;

namespace MovieTools.Tests.Collections;

public class CollectionSourcesTests
{
    [Test]
    public void From_BuildsThreeSourcesFromSettings()
    {
        var settings = new AppSettings
        {
            PostersFolder = @"D:\P",
            QuotesFolder = @"D:\Q",
            PlaylistsFolder = @"D:\Pl"
        };

        Assert.That(CollectionSources.From(settings), Is.EqualTo(
        [
            new CollectionSource("Posters", @"D:\P", CollectionNaming.Posters),
            new CollectionSource("Quotes", @"D:\Q", CollectionNaming.Quotes),
            new CollectionSource("Playlists", @"D:\Pl", CollectionNaming.Playlists),
        ]));
    }

    [Test]
    public void PathOf_JoinsFolderIdAndExtension() =>
    Assert.That(new CollectionSource("Quotes", "folder", CollectionNaming.Quotes).PathOf("f_A_2000"),
        Is.EqualTo(Path.Combine("folder", "f_A_2000.md")));
}