namespace MovieTools.Core;

public static class CollectionSources
{
    public static List<CollectionSource> From(AppSettings settings) =>
    [
        new("Posters", settings.PostersFolder, CollectionNaming.Posters),
        new("Quotes", settings.QuotesFolder, CollectionNaming.Quotes),
        new("Soundtracks", settings.SoundtracksFolder, CollectionNaming.Playlists),
    ];
}