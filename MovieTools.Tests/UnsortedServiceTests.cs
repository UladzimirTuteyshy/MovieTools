using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class UnsortedServiceTests : TempDirTests
{
    private string Make(string folder, params string[] names)
    {
        string path = PathOf(folder);
        Directory.CreateDirectory(path);
        foreach (var name in names)
            File.WriteAllBytes(Path.Combine(path, name), []);
        return path;
    }

    private static string[] Names(string folder) =>
        [.. Directory.GetFiles(folder).Select(path => Path.GetFileName(path)!).Order(StringComparer.Ordinal)];

    private static CollectionSource Posters(string folder) => new("Posters", folder, CollectionNaming.Posters);

    private static CollectionSource Quotes(string folder) => new("Quotes", folder, CollectionNaming.Quotes);

    private static CollectionSource Playlists(string folder) => new("Soundtracks", folder, CollectionNaming.Playlists);

    private static UnsortedAssignment Assign(CollectionSource source, string path, string id) => new(source, path, id);

    [Test]
    public void Scan_ListsUnmatchedFilesAvailableIdsAndNextNumber()
    {
        string posters = Make("Posters", "0001-f_A_2000.jpg", "0002-random.jpg", "0003-f_B_2001.jpg", "notes.txt");

        var report = UnsortedService.Scan([Posters(posters)], ["f_A_2000", "f_B_2001", "f_C_2002"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Files, Is.EqualTo([new UnsortedFile("Posters", Path.Combine(posters, "0002-random.jpg"), null)]));
            Assert.That(report.AvailableIds["Posters"], Is.EqualTo(["f_C_2002"]));
            Assert.That(report.NextNumbers["Posters"], Is.EqualTo(4));
            Assert.That(report.Skipped, Is.Empty);
        }
    }

    [Test]
    public void Scan_SuggestsClosestId()
    {
        string quotes = Make("Quotes", "f_Abcf_2000.md");

        var report = UnsortedService.Scan([Quotes(quotes)], ["f_Abcd_2000", "f_Abce_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Files, Has.Count.EqualTo(1));
            Assert.That(report.Files[0].Suggested, Is.EqualTo("f_Abcd_2000"));
            Assert.That(report.AvailableIds["Quotes"], Is.EqualTo(["f_Abcd_2000", "f_Abce_2000"]));
        }
    }

    [Test]
    public void Scan_ConfidentPairsAreNotListed()
    {
        string quotes = Make("Quotes", "f_Елки_2010.md");

        var report = UnsortedService.Scan([Quotes(quotes)], ["f_Ёлки_2010"]);

        Assert.That(report.Files, Is.Empty);
    }

    [Test]
    public void Scan_MissingFolder_IsSkipped()
    {
        var report = UnsortedService.Scan([Quotes(PathOf("nope"))], ["f_A_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Skipped, Is.EqualTo(["Quotes"]));
            Assert.That(report.Files, Is.Empty);
        }
    }

    [Test]
    public void Scan_NextNumber_IgnoresUnnumberedAndNonJpgFiles()
    {
        string posters = Make("Posters", "0005-a.jpg", "cover.jpg", "0009-readme.txt");

        Assert.That(UnsortedService.Scan([Posters(posters)], ["f_A"]).NextNumbers["Posters"], Is.EqualTo(6));
    }

    [Test]
    public void Scan_NextNumber_EmptyFolderStartsAtOne()
    {
        string posters = Make("Posters");

        Assert.That(UnsortedService.Scan([Posters(posters)], ["f_A"]).NextNumbers["Posters"], Is.EqualTo(1));
    }

    [Test]
    public void Targets_Quote_UsesIdAndKeepsExtension() =>
        Assert.That(
            UnsortedService.Targets([Assign(Quotes(@"D:\Q"), @"D:\Q\random.md", "f_A_2000")], 0).Select(t => t.NewName),
            Is.EqualTo(["f_A_2000.md"]));

    [Test]
    public void Targets_Playlist_KeepsExtensionCase() =>
        Assert.That(
            UnsortedService.Targets([Assign(Playlists(@"D:\S"), @"D:\S\x.M3U8", "f_A_2000")], 0).Select(t => t.NewName),
            Is.EqualTo(["f_A_2000.M3U8"]));

    [Test]
    public void Targets_UnnumberedPosters_GetSequentialNumbers() =>
        Assert.That(
            UnsortedService.Targets(
            [
                Assign(Posters(@"D:\P"), @"D:\Downloads\a.jpg", "f_A"),
                Assign(Posters(@"D:\P"), @"D:\P\b.jpg", "f_B"),
            ], 5).Select(t => t.NewName),
            Is.EqualTo(["0005-f_A.jpg", "0006-f_B.jpg"]));

    [Test]
    public void Targets_NumberedPoster_KeepsItsNumberAndDoesNotUseNext() =>
        Assert.That(
            UnsortedService.Targets(
            [
                Assign(Posters(@"D:\P"), @"D:\P\0473-old.jpg", "f_A"),
                Assign(Posters(@"D:\P"), @"D:\P\new.jpg", "f_B"),
            ], 5).Select(t => t.NewName),
            Is.EqualTo(["0473-f_A.jpg", "0005-f_B.jpg"]));

    [Test]
    public void Targets_WrongExtension_Throws() =>
        Assert.Throws<ArgumentException>(
            () => UnsortedService.Targets([Assign(Quotes(@"D:\Q"), @"D:\Q\x.txt", "f_A")], 0));

    [Test]
    public void Apply_RenamesFileInsideFolder()
    {
        string quotes = Make("Quotes", "random.md");

        var outcome = UnsortedService.Apply([Assign(Quotes(quotes), Path.Combine(quotes, "random.md"), "f_A_2000")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.EqualTo(1));
            Assert.That(outcome.Errors, Is.Empty);
            Assert.That(Names(quotes), Is.EqualTo(["f_A_2000.md"]));
        }
    }

    [Test]
    public void Apply_MovesExternalPosterWithNextNumber()
    {
        string posters = Make("Posters", "0001-f_A.jpg", "0002-f_B.jpg");
        string downloads = Make("Downloads", "pic.jpg");

        UnsortedService.Apply([Assign(Posters(posters), Path.Combine(downloads, "pic.jpg"), "f_C")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Names(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_B.jpg", "0003-f_C.jpg"]));
            Assert.That(Names(downloads), Is.Empty);
        }
    }

    [Test]
    public void Apply_NumbersNewPostersInRowOrder()
    {
        string posters = Make("Posters", "0001-f_A.jpg", "y.jpg");
        string downloads = Make("Downloads", "x.jpg");

        UnsortedService.Apply(
        [
            Assign(Posters(posters), Path.Combine(downloads, "x.jpg"), "f_X"),
            Assign(Posters(posters), Path.Combine(posters, "y.jpg"), "f_Y"),
        ]);

        Assert.That(Names(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_X.jpg", "0003-f_Y.jpg"]));
    }

    [Test]
    public void Apply_NumberedPoster_KeepsItsNumber()
    {
        string posters = Make("Posters", "0001-f_A.jpg", "0002-old.jpg");

        UnsortedService.Apply([Assign(Posters(posters), Path.Combine(posters, "0002-old.jpg"), "f_B")]);

        Assert.That(Names(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_B.jpg"]));
    }

    [Test]
    public void Apply_SameIdTwice_ReportsErrorAndChangesNothing()
    {
        string quotes = Make("Quotes", "a.md", "b.md");

        var outcome = UnsortedService.Apply(
        [
            Assign(Quotes(quotes), Path.Combine(quotes, "a.md"), "f_A"),
            Assign(Quotes(quotes), Path.Combine(quotes, "b.md"), "F_A"),
        ]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(outcome.Errors[0], Does.Contain("same id"));
            Assert.That(Names(quotes), Is.EqualTo(["a.md", "b.md"]));
        }
    }

    [Test]
    public void Apply_InvalidId_ReportsError()
    {
        string quotes = Make("Quotes", "a.md");

        var outcome = UnsortedService.Apply([Assign(Quotes(quotes), Path.Combine(quotes, "a.md"), "bad:id")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(Names(quotes), Is.EqualTo(["a.md"]));
        }
    }

    [Test]
    public void Apply_ExistingTarget_ReportsErrorAndChangesNothing()
    {
        string quotes = Make("Quotes", "a.md", "f_A.md");

        var outcome = UnsortedService.Apply([Assign(Quotes(quotes), Path.Combine(quotes, "a.md"), "f_A")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(Names(quotes), Is.EqualTo(["a.md", "f_A.md"]));
        }
    }

    [Test]
    public void Apply_FailureInOneCollection_DoesNotAffectOthers()
    {
        string posters = Make("Posters", "0001-f_A.jpg", "x.jpg");
        string quotes = Make("Quotes", "q.md");
        using var locked = new FileStream(Path.Combine(quotes, "q.md"), FileMode.Open, FileAccess.Read, FileShare.None);

        var outcome = UnsortedService.Apply(
        [
            Assign(Posters(posters), Path.Combine(posters, "x.jpg"), "f_X"),
            Assign(Quotes(quotes), Path.Combine(quotes, "q.md"), "f_Q"),
        ]);

        locked.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.EqualTo(1));
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(outcome.Errors[0], Does.StartWith("Quotes:"));
            Assert.That(Names(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_X.jpg"]));
            Assert.That(Names(quotes), Is.EqualTo(["q.md"]));
        }
    }
}