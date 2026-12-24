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

    [Test]
    public void DescribeMissing_NothingThere_NamesBoth()
    {
        string nowhere = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var source = new CollectionSource("Quotes", nowhere, CollectionNaming.Quotes);

        Assert.That(source.DescribeMissing(nowhere), Is.EqualTo("No movie log · No folder: Quotes"));
    }

    [Test]
    public void DescribeMissing_BothThere_IsNull()
    {
        var source = new CollectionSource("Quotes", Path.GetTempPath(), CollectionNaming.Quotes);

        Assert.That(source.DescribeMissing(Environment.ProcessPath!), Is.Null);
    }
}