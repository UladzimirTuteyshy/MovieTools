using MovieTools.Core;
using NUnit.Framework;
using Path = System.IO.Path;

namespace MovieTools.Tests;

public class SettingsServiceTests
{
    private string _dir = "";
    private string SettingsPath => Path.Combine(_dir, "settings.json");

    [SetUp]
    public void SetUp()
    {
        _dir = Path.Combine(Path.GetTempPath(), "MovieTools_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    [TearDown]
    public void TearDown() => Directory.Delete(_dir, true);

    [Test]
    public void Load_NoFile_CreatesDefaults()
    {
        var settings = new SettingsService(SettingsPath).Load();

        Assert.That(settings.PosterWidth, Is.EqualTo(1000));
        Assert.That(settings.PosterHeight, Is.EqualTo(1500));
        Assert.That(File.Exists(SettingsPath), Is.True);
    }

    [Test]
    public void SaveThenLoad_RoundTrips()
    {
        var service = new SettingsService(SettingsPath);
        var settings = service.Load();
        settings.PostersFolder = @"D:\Фильмы\Постеры";
        settings.PosterWidth = 800;
        service.Save(settings);

        var loaded = new SettingsService(SettingsPath).Load();

        Assert.That(loaded.PostersFolder, Is.EqualTo(@"D:\Фильмы\Постеры"));
        Assert.That(loaded.PosterWidth, Is.EqualTo(800));
    }

    [Test]
    public void Load_BrokenFile_KeepsCopyAndReturnsDefaults()
    {
        File.WriteAllText(SettingsPath, "{ not json");

        var settings = new SettingsService(SettingsPath).Load();

        Assert.That(settings.PosterWidth, Is.EqualTo(1000));
        Assert.That(File.Exists(SettingsPath + ".bad"), Is.True);
    }

    [Test]
    public void Load_MissingProperties_UseDefaults()
    {
        File.WriteAllText(SettingsPath, "{ \"PosterWidth\": 500 }");

        var settings = new SettingsService(SettingsPath).Load();

        Assert.That(settings.PosterWidth, Is.EqualTo(500));
        Assert.That(settings.PosterHeight, Is.EqualTo(1500));
    }

    [Test]
    public void Save_LeavesNoTempFile()
    {
        new SettingsService(SettingsPath).Save(new AppSettings());

        Assert.That(Directory.GetFiles(_dir).Select(p => Path.GetFileName(p)),
            Is.EqualTo(new[] { "settings.json" }));
    }
}