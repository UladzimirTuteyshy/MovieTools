using MovieTools.Core.Collections;

namespace MovieTools.Tests.Collections;

public class FileTemplatesTests
{
    private static readonly string NewLine = Environment.NewLine;

    [Test]
    public void Quote_IsBlankLineHeaderSeparatorAndEmptyRow() =>
    Assert.That(FileTemplates.Quote,
        Is.EqualTo(NewLine + "|**Localized**|**Original**|" + NewLine + "|-|-|" + NewLine + "| | |" + NewLine));

    [Test]
    public void Playlist_WithoutTracks_HasOnlyHeader() =>
        Assert.That(FileTemplates.Playlist([]), Is.EqualTo("#EXTM3U" + NewLine));

    [Test]
    public void Playlist_WritesTracksInOrder() =>
        Assert.That(FileTemplates.Playlist([@"D:\Music\b.mp3", @"D:\Music\a.mp3"]),
            Is.EqualTo("#EXTM3U" + NewLine + @"D:\Music\b.mp3" + NewLine + @"D:\Music\a.mp3" + NewLine));

    [Test]
    public void Playlist_SkipsDuplicateTracks() =>
        Assert.That(FileTemplates.Playlist([@"D:\Music\a.mp3", @"d:\music\A.MP3"]),
            Is.EqualTo("#EXTM3U" + NewLine + @"D:\Music\a.mp3" + NewLine));
}