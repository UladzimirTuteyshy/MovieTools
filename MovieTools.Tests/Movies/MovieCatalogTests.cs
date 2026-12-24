using MovieTools.Core.Movies;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Movies;

public class MovieCatalogTests : TempDirTests
{
    private int _version;

    private string LogPath => PathOf("movie_log.xlsx");

    private void CreateLog(params (string Id, string Original, string Year)[] films)
    {
        MovieLogFile.Create(LogPath, films);
        File.SetLastWriteTimeUtc(LogPath, DateTime.UtcNow.AddMinutes(++_version));
    }

    [Test]
    public void Refresh_FirstRead_LoadsEntries()
    {
        CreateLog(("f_A_2000", "A", "2000"));
        var catalog = new MovieCatalog();

        bool changed = catalog.Refresh(LogPath);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(changed, Is.True);
            Assert.That(catalog.Entries, Is.EqualTo(
            [
                new MovieEntry("f", "f_A_2000", "A", "2000"),
                new MovieEntry("s", "s_Series_2000", "Series", "2000"),
            ]));
        }
    }

    [Test]
    public void Refresh_UnchangedFile_KeepsSameEntries()
    {
        CreateLog(("f_A_2000", "A", "2000"));
        var catalog = new MovieCatalog();
        catalog.Refresh(LogPath);
        var entries = catalog.Entries;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(catalog.Refresh(LogPath), Is.False);
            Assert.That(catalog.Entries, Is.SameAs(entries));
        }
    }

    [Test]
    public void Refresh_ChangedFile_ReadsAgain()
    {
        CreateLog(("f_A_2000", "A", "2000"));
        var catalog = new MovieCatalog();
        catalog.Refresh(LogPath);

        CreateLog(("f_A_2000", "A", "2000"), ("f_B_2001", "B", "2001"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(catalog.Refresh(LogPath), Is.True);
            Assert.That(catalog.Entries.Select(e => e.Id), Is.EqualTo(["f_A_2000", "f_B_2001", "s_Series_2000"]));
        }
    }

    [Test]
    public void Refresh_FileDisappears_ClearsEntriesOnce()
    {
        CreateLog(("f_A_2000", "A", "2000"));
        var catalog = new MovieCatalog();
        catalog.Refresh(LogPath);
        File.Delete(LogPath);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(catalog.Refresh(LogPath), Is.True);
            Assert.That(catalog.Entries, Is.Empty);
            Assert.That(catalog.Refresh(LogPath), Is.False);
        }
    }

    [Test]
    public void Refresh_EmptyPath_HasNoEntries()
    {
        var catalog = new MovieCatalog();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(catalog.Refresh(""), Is.False);
            Assert.That(catalog.Entries, Is.Empty);
        }
    }

    [Test]
    public void Refresh_BrokenFile_ThrowsKeepsPreviousEntriesAndRetriesLater()
    {
        CreateLog(("f_A_2000", "A", "2000"));
        var catalog = new MovieCatalog();
        catalog.Refresh(LogPath);
        var before = catalog.Entries;
        File.WriteAllText(LogPath, "not a workbook");
        File.SetLastWriteTimeUtc(LogPath, DateTime.UtcNow.AddMinutes(++_version));

        Assert.Catch<Exception>(() => catalog.Refresh(LogPath));
        Assert.That(catalog.Entries, Is.SameAs(before));

        CreateLog(("f_B_2001", "B", "2001"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(catalog.Refresh(LogPath), Is.True);
            Assert.That(catalog.Entries[0].Id, Is.EqualTo("f_B_2001"));
        }
    }

    [Test]
    public void ReadIds_ReturnsEachIdOnce()
    {
        CreateLog(("f_A_2000", "A", "2000"), ("F_a_2000", "A", "2000"));

        Assert.That(new MovieCatalog().ReadIds(LogPath), Is.EqualTo(["f_A_2000", "s_Series_2000"]));
    }
}