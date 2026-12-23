using MovieTools.Core.Playlists;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Playlists;

public class PlaylistRelinkerTests : TempDirTests
{
    private static List<string> Items(params ReadOnlySpan<string> items) => [.. items];

    private string Write(string name, params ReadOnlySpan<string> lines)
    {
        string path = PathOf(name);
        File.WriteAllLines(path, lines.ToArray());
        return path;
    }

    [TestCase(@"D:\Old\Sub\a.mp3", @"D:\Old", @"E:\New", @"E:\New\Sub\a.mp3")]
    [TestCase(@"d:/old/a.mp3", @"D:\Old\", @"E:\New\", @"E:\New\a.mp3")]
    [TestCase(@"D:\a.mp3", @"D:\", @"E:\Music", @"E:\Music\a.mp3")]
    public void Rebase_TrackUnderTheOldFolder_MovesToTheNewOne(
        string track, string oldFolder, string newFolder, string expected) =>
        Assert.That(PlaylistRelinker.Rebase(track, oldFolder, newFolder), Is.EqualTo(expected));

    [TestCase(@"D:\Old2\a.mp3", @"D:\Old")]
    [TestCase(@"C:\Old\a.mp3", @"D:\Old")]
    [TestCase(@"D:\Old", @"D:\Old")]
    [TestCase(@"D:\Old\", @"D:\Old")]
    [TestCase(@"Music\a.mp3", @"D:\Old")]
    public void Rebase_TrackOutsideTheOldFolder_IsNull(string track, string oldFolder) =>
        Assert.That(PlaylistRelinker.Rebase(track, oldFolder, @"E:\New"), Is.Null);

    [Test]
    public void Scan_CountsPlaylistsAndTracksUnderTheOldFolder()
    {
        Write("a.m3u8", "#EXTM3U", @"D:\Old\1.mp3", @"D:\Old\Sub\2.mp3", @"C:\Other\3.mp3");
        Write("b.m3u8", "#EXTM3U", @"C:\Other\4.mp3");
        Write("c.m3u8", "#EXTM3U", @"D:\Old\5.mp3");

        var scan = PlaylistRelinker.Scan(Dir, @"D:\Old");

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(scan.Playlists.Select(path => Path.GetFileName(path)), Is.EqualTo(Items("a.m3u8", "c.m3u8")));
            Assert.That(scan.Tracks, Is.EqualTo(3));
            Assert.That(scan.Errors, Is.Empty);
        }
    }

    [Test]
    public void Apply_ChangesOnlyTracksUnderTheOldFolderAndKeepsOtherLines()
    {
        string path = Write("a.m3u8", "#EXTM3U", "#EXTINF:1,Song", @"D:\Old\1.mp3", @"C:\Other\2.mp3", "");
        var scan = PlaylistRelinker.Scan(Dir, @"D:\Old");

        var result = PlaylistRelinker.Apply(scan, @"D:\Old", @"E:\New");

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(File.ReadAllLines(path),
                    Is.EqualTo(Items("#EXTM3U", "#EXTINF:1,Song", @"E:\New\1.mp3", @"C:\Other\2.mp3", "")));
            Assert.That(result.Playlists, Is.EqualTo(1));
            Assert.That(result.Tracks, Is.EqualTo(1));
            Assert.That(result.Errors, Is.Empty);
            Assert.That(FileNames(), Is.EqualTo(Items("a.m3u8")));
        }
    }

    [Test]
    public void Apply_LockedPlaylist_IsReportedAndTheOthersAreStillUpdated()
    {
        string locked = Write("a.m3u8", "#EXTM3U", @"D:\Old\1.mp3");
        string free = Write("b.m3u8", "#EXTM3U", @"D:\Old\2.mp3");
        var scan = PlaylistRelinker.Scan(Dir, @"D:\Old");
        using var hold = new FileStream(locked, FileMode.Open, FileAccess.Read, FileShare.None);

        var result = PlaylistRelinker.Apply(scan, @"D:\Old", @"E:\New");

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Playlists, Is.EqualTo(1));
            Assert.That(result.Errors, Has.Count.EqualTo(1));
            Assert.That(File.ReadAllLines(free), Is.EqualTo(Items("#EXTM3U", @"E:\New\2.mp3")));
        }
    }

    [Test]
    public void Apply_PlaylistUnreadableDuringScan_StaysInTheErrors()
    {
        string locked = Write("a.m3u8", "#EXTM3U", @"D:\Old\1.mp3");
        Write("b.m3u8", "#EXTM3U", @"D:\Old\2.mp3");
        RelinkScan scan;
        using (new FileStream(locked, FileMode.Open, FileAccess.Read, FileShare.None))
            scan = PlaylistRelinker.Scan(Dir, @"D:\Old");

        var result = PlaylistRelinker.Apply(scan, @"D:\Old", @"E:\New");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Playlists, Is.EqualTo(1));
            Assert.That(result.Errors, Has.Count.EqualTo(1));
        }
    }
}