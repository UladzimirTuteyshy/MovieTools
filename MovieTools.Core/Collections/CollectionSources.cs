using MovieTools.Core.Settings;

namespace MovieTools.Core.Collections;

public record CollectionSource(string Name, string Folder, CollectionNaming Naming)
{
    /// <summary>Path of the file for an id. Not for numbered collections (posters).</summary>
    public string PathOf(string id) => Path.Combine(Folder, id + Naming.Extension);
}

public static class CollectionSources
{
    public static List<CollectionSource> From(AppSettings settings) =>
    [
        new("Posters", settings.PostersFolder, CollectionNaming.Posters),
        new("Quotes", settings.QuotesFolder, CollectionNaming.Quotes),
        new("Soundtracks", settings.SoundtracksFolder, CollectionNaming.Playlists),
    ];
}