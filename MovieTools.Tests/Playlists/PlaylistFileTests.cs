using System.Text;
using MovieTools.Core.Collections;
using MovieTools.Core.Playlists;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Playlists;

public class PlaylistFileTests : TempDirTests
{
    private static List<string> Ids(params ReadOnlySpan<string> ids) => [.. ids];

    private string Write(string name, string text, Encoding? encoding = null)
    {
        string path = PathOf(name);
        File.WriteAllText(path, text, encoding ?? new UTF8Encoding(false));
        return path;
    }

    [Test]
    public void Read_SkipsHeaderCommentsAndBlankLines()
    {
        string text = string.Join(Environment.NewLine,
            "#EXTM3U", "", "#EXTINF:1,Song", @"D:\Music\a.mp3", @"  D:\Music\b.mp3  ", "");
        string path = Write("f_A_2000.m3u8", text);

        Assert.That(PlaylistFile.Read(path), Is.EqualTo(Ids(@"D:\Music\a.mp3", @"D:\Music\b.mp3")));
    }

    [Test]
    public void Read_HandlesCyrillicWithAndWithoutBom()
    {
        string text = "#EXTM3U" + Environment.NewLine + @"D:\Музыка\Трек.mp3" + Environment.NewLine;
        string plain = Write("a.m3u8", text);
        string bom = Write("b.m3u8", text, new UTF8Encoding(true));

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(PlaylistFile.Read(plain), Is.EqualTo(Ids(@"D:\Музыка\Трек.mp3")));
            Assert.That(PlaylistFile.Read(bom), Is.EqualTo(Ids(@"D:\Музыка\Трек.mp3")));
        }
    }

    [Test]
    public void Save_ReplacesContentAndLeavesNoTempFiles()
    {
        string path = Write("f_A_2000.m3u8", "#EXTM3U" + Environment.NewLine + @"D:\Old.mp3" + Environment.NewLine);

        PlaylistFile.Save(path, [@"D:\Music\b.mp3", @"D:\Music\a.mp3"]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(File.ReadAllText(path), Is.EqualTo(FileTemplates.Playlist([@"D:\Music\b.mp3", @"D:\Music\a.mp3"])));
            Assert.That(FileNames(), Is.EqualTo(Ids("f_A_2000.m3u8")));
        }
    }

    [Test]
    public void Save_RoundTripsCyrillicAndSkipsDuplicates()
    {
        string path = Write("f_A_2000.m3u8", "#EXTM3U" + Environment.NewLine);

        PlaylistFile.Save(path, [@"D:\Музыка\Трек.mp3", @"d:\музыка\ТРЕК.mp3"]);

        Assert.That(PlaylistFile.Read(path), Is.EqualTo(Ids(@"D:\Музыка\Трек.mp3")));
    }

    [Test]
    public void Save_MissingFile_ThrowsAndCreatesNothing()
    {
        string path = PathOf("f_A_2000.m3u8");

        using var scope = Assert.EnterMultipleScope();
        Assert.Throws<FileNotFoundException>(() => PlaylistFile.Save(path, [@"D:\a.mp3"]));
        Assert.That(FileNames(), Is.Empty);
    }

    [Test]
    public void Save_WhenReplaceFails_KeepsOriginalAndRemovesTempFile()
    {
        string path = Write("f_A_2000.m3u8", "#EXTM3U" + Environment.NewLine + @"D:\Old.mp3" + Environment.NewLine);
        string original = File.ReadAllText(path);
        File.SetAttributes(path, FileAttributes.ReadOnly);

        try
        {
            using var scope = Assert.EnterMultipleScope();
            Assert.Throws<UnauthorizedAccessException>(() => PlaylistFile.Save(path, [@"D:\New.mp3"]));
            using (Assert.EnterMultipleScope())
            {
                Assert.That(File.ReadAllText(path), Is.EqualTo(original));
                Assert.That(FileNames(), Is.EqualTo(Ids("f_A_2000.m3u8")));
            }
        }
        finally
        {
            File.SetAttributes(path, FileAttributes.Normal);
        }
    }

    [Test]
    public void Count_CountsTracksAndSkipsHeaderCommentsAndBlankLines()
    {
        string text = string.Join(Environment.NewLine,
            "#EXTM3U", "", "#EXTINF:1,Song", @"D:\Music\a.mp3", @"  D:\Music\b.mp3  ", "");
        string path = Write("f_A_2000.m3u8", text);

        Assert.That(PlaylistFile.Count(path), Is.EqualTo(2));
    }
}