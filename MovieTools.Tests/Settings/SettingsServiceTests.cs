using MovieTools.Core.Settings;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Settings;

public class SettingsServiceTests : TempDirTests
{
    private string SettingsPath => PathOf("settings.json");

    [Test]
    public void Load_NoFile_CreatesDefaults()
    {
        var settings = new SettingsService(SettingsPath).Load();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(settings.PosterWidth, Is.EqualTo(1000));
            Assert.That(settings.PosterHeight, Is.EqualTo(1500));
            Assert.That(File.Exists(SettingsPath), Is.True);
        }
    }

    [Test]
    public void SaveThenLoad_RoundTrips()
    {
        var service = new SettingsService(SettingsPath);
        var settings = service.Load();
        settings.PostersFolder = @"D:\Фильмы\Постеры";
        settings.PosterWidth = 800;
        settings.MovieLogPath = @"D:\Collections\Movies\movie_log.xlsx";
        settings.QuotesFolder = @"D:\Collections\Movies\Quotes";
        settings.PlaylistsFolder = @"D:\Collections\Movies\Playlists";
        service.Save(settings);

        var loaded = new SettingsService(SettingsPath).Load();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(loaded.PostersFolder, Is.EqualTo(@"D:\Фильмы\Постеры"));
            Assert.That(loaded.MovieLogPath, Is.EqualTo(@"D:\Collections\Movies\movie_log.xlsx"));
            Assert.That(loaded.PosterWidth, Is.EqualTo(800));
            Assert.That(loaded.QuotesFolder, Is.EqualTo(@"D:\Collections\Movies\Quotes"));
            Assert.That(loaded.PlaylistsFolder, Is.EqualTo(@"D:\Collections\Movies\Playlists"));
        }
    }

    [Test]
    public void Load_BrokenFile_KeepsCopyAndReturnsDefaults()
    {
        File.WriteAllText(SettingsPath, "{ not json");

        var settings = new SettingsService(SettingsPath).Load();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(settings.PosterWidth, Is.EqualTo(1000));
            Assert.That(File.ReadAllText(SettingsPath + ".bad"), Is.EqualTo("{ not json"));
        }
    }

    [Test]
    public void Load_BrokenFile_ReplacesItWithDefaults()
    {
        File.WriteAllText(SettingsPath, "{ not json");
        new SettingsService(SettingsPath).Load();

        Assert.That(new SettingsService(SettingsPath).Load().PosterHeight, Is.EqualTo(1500));
    }

    [Test]
    public void Load_MissingProperties_UseDefaults()
    {
        File.WriteAllText(SettingsPath, "{ \"PosterWidth\": 500 }");

        var settings = new SettingsService(SettingsPath).Load();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(settings.PosterWidth, Is.EqualTo(500));
            Assert.That(settings.PosterHeight, Is.EqualTo(1500));
        }
    }

    [Test]
    public void Save_LeavesNoTempFile()
    {
        new SettingsService(SettingsPath).Save(new AppSettings());

        Assert.That(FileNames(), Is.EqualTo(["settings.json"]));
    }

    [Test]
    public void Save_CreatesMissingDirectory()
    {
        var path = PathOf(Path.Combine("nested", "settings.json"));

        new SettingsService(path).Save(new AppSettings());

        Assert.That(File.Exists(path), Is.True);
    }

    [Test]
    public void Load_NullText_GetsTheDefault()
    {
        File.WriteAllText(SettingsPath, """{ "MovieLogPath": null, "Proportion": null, "PosterWidth": 500 }""");

        var settings = new SettingsService(SettingsPath).Load();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(settings.MovieLogPath, Is.Empty);
            Assert.That(settings.Proportion, Is.EqualTo("2:3"));
            Assert.That(settings.PosterWidth, Is.EqualTo(500));
        }
    }
}