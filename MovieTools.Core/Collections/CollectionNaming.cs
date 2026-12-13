using MovieTools.Core.Posters;

namespace MovieTools.Core.Collections;

public record NamedFile(string Prefix, string Id, string Extension)
{
    public string Name => Prefix + Id + Extension;
}

public record CollectionNaming(string Extension, bool Numbered)
{
    public static readonly CollectionNaming Posters = new(".jpg", true);
    public static readonly CollectionNaming Quotes = new(FileTemplates.QuoteExtension, false);
    public static readonly CollectionNaming Playlists = new(FileTemplates.PlaylistExtension, false);

    public NamedFile? Split(string fileName)
    {
        if (!fileName.EndsWith(Extension, StringComparison.OrdinalIgnoreCase)) return null;

        string stem = fileName[..^Extension.Length];
        string prefix = Numbered && PosterFile.TryParse(fileName, out _)
            ? fileName[..(fileName.IndexOf('-') + 1)]
            : "";

        return new NamedFile(prefix, stem[prefix.Length..], fileName[^Extension.Length..]);
    }
}