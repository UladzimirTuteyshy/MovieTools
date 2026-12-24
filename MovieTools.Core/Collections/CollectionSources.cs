using MovieTools.Core.Settings;

namespace MovieTools.Core.Collections;

public record CollectionSource(string Name, string Folder, CollectionNaming Naming)
{
    /// <summary>Path of the file for an id. Not for numbered collections (posters).</summary>
    public string PathOf(string id) => Path.Combine(Folder, id + Naming.Extension);

    /// <summary>What is not there to work with, or null when both the movie log and the folder exist.</summary>
    public string? DescribeMissing(string movieLog)
    {
        var missing = new List<string>(2);
        if (!File.Exists(movieLog)) missing.Add("No movie log");
        if (!Directory.Exists(Folder)) missing.Add($"No folder: {Name}");
        return missing.Count > 0 ? string.Join(" · ", missing) : null;
    }
}

public static class CollectionSources
{
    public const string Posters = "Posters";
    public const string Quotes = "Quotes";
    public const string Playlists = "Playlists";

    public static List<CollectionSource> From(AppSettings settings) =>
    [
        new(Posters, settings.PostersFolder, CollectionNaming.Posters),
        new(Quotes, settings.QuotesFolder, CollectionNaming.Quotes),
        new(Playlists, settings.PlaylistsFolder, CollectionNaming.Playlists),
    ];

    public static CollectionSource Find(AppSettings settings, string name) =>
        From(settings).FirstOrDefault(source => source.Name == name)
        ?? throw new ArgumentException($"Unknown collection \"{name}\".", nameof(name));
}