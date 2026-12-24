using MovieTools.Core.Collections;
using MovieTools.Core.Unsorted;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Unsorted;

public class UnsortedServiceTests : TempDirTests
{
    private static CollectionSource Posters(string folder) => new("Posters", folder, CollectionNaming.Posters);

    private static CollectionSource Quotes(string folder) => new("Quotes", folder, CollectionNaming.Quotes);

    private static UnsortedRequest Req(CollectionSource source, string path, string id, int? number = null) =>
        new(source, path, id, number);

    [Test]
    public void Scan_ListsUnmatchedFilesAvailableIdsAndNextNumber()
    {
        string posters = MakeFolder("Posters", "0001-f_A_2000.jpg", "0002-random.jpg", "0003-f_B_2001.jpg", "notes.txt");

        var report = UnsortedService.Scan([Posters(posters)], ["f_A_2000", "f_B_2001", "f_C_2002"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Files,
                Is.EqualTo([new UnsortedFile("Posters", Path.Combine(posters, "0002-random.jpg"), null)]));
            Assert.That(report.States["Posters"].GetAvailableIds(), Is.EqualTo(["f_C_2002"]));
            Assert.That(report.States["Posters"].GetNextNumber(), Is.EqualTo(4));
            Assert.That(report.Skipped, Is.Empty);
        }
    }

    [Test]
    public void Scan_SuggestsClosestId()
    {
        string quotes = MakeFolder("Quotes", "f_Abcf_2000.md");

        var report = UnsortedService.Scan([Quotes(quotes)], ["f_Abcd_2000", "f_Abce_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Files, Has.Count.EqualTo(1));
            Assert.That(report.Files[0].Suggested, Is.EqualTo("f_Abcd_2000"));
            Assert.That(report.States["Quotes"].GetAvailableIds(), Is.EqualTo(["f_Abcd_2000", "f_Abce_2000"]));
        }
    }

    [Test]
    public void Scan_ConfidentPairsAreNotListed()
    {
        string quotes = MakeFolder("Quotes", "f_Елки_2010.md");

        Assert.That(UnsortedService.Scan([Quotes(quotes)], ["f_Ёлки_2010"]).Files, Is.Empty);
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
        string posters = MakeFolder("Posters", "0005-a.jpg", "cover.jpg", "0009-readme.txt");

        Assert.That(UnsortedService.Scan([Posters(posters)], ["f_A"]).States["Posters"].GetNextNumber(), Is.EqualTo(6));
    }

    [Test]
    public void Apply_RenamesFileInsideFolder()
    {
        string quotes = MakeFolder("Quotes", "random.md");

        var outcome = UnsortedService.Apply(
            [Req(Quotes(quotes), Path.Combine(quotes, "random.md"), "f_A_2000")], ["f_A_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.EqualTo(1));
            Assert.That(outcome.Errors, Is.Empty);
            Assert.That(FileNames(quotes), Is.EqualTo(["f_A_2000.md"]));
        }
    }

    [Test]
    public void Apply_MovesExternalPosterWithNextNumber()
    {
        string posters = MakeFolder("Posters", "0001-f_A.jpg", "0002-f_B.jpg");
        string downloads = MakeFolder("Downloads", "pic.jpg");

        UnsortedService.Apply(
            [Req(Posters(posters), Path.Combine(downloads, "pic.jpg"), "f_C")], ["f_A", "f_B", "f_C"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FileNames(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_B.jpg", "0003-f_C.jpg"]));
            Assert.That(FileNames(downloads), Is.Empty);
        }
    }

    [Test]
    public void Apply_NumbersNewPostersInRowOrder()
    {
        string posters = MakeFolder("Posters", "0001-f_A.jpg", "y.jpg");
        string downloads = MakeFolder("Downloads", "x.jpg");

        UnsortedService.Apply(
        [
            Req(Posters(posters), Path.Combine(downloads, "x.jpg"), "f_X"),
            Req(Posters(posters), Path.Combine(posters, "y.jpg"), "f_Y"),
        ], ["f_A", "f_X", "f_Y"]);

        Assert.That(FileNames(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_X.jpg", "0003-f_Y.jpg"]));
    }

    [Test]
    public void Apply_InsertsPosterAtTypedNumber()
    {
        string posters = MakeFolder("Posters", "0001-f_A.jpg", "0002-f_B.jpg", "0003-f_C.jpg");
        string downloads = MakeFolder("Downloads", "new.jpg");

        UnsortedService.Apply(
            [Req(Posters(posters), Path.Combine(downloads, "new.jpg"), "f_N", 2)], ["f_A", "f_B", "f_C", "f_N"]);

        Assert.That(FileNames(posters),
            Is.EqualTo(["0001-f_A.jpg", "0002-f_N.jpg", "0003-f_B.jpg", "0004-f_C.jpg"]));
    }

    [Test]
    public void Apply_NumberedPoster_KeepsItsNumber()
    {
        string posters = MakeFolder("Posters", "0001-f_A.jpg", "0002-old.jpg");

        UnsortedService.Apply(
            [Req(Posters(posters), Path.Combine(posters, "0002-old.jpg"), "f_B")], ["f_A", "f_B"]);

        Assert.That(FileNames(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_B.jpg"]));
    }

    [Test]
    public void Apply_IdThatAlreadyHasFile_ChangesNothing()
    {
        string quotes = MakeFolder("Quotes", "a.md", "f_A.md");

        var outcome = UnsortedService.Apply([Req(Quotes(quotes), Path.Combine(quotes, "a.md"), "f_A")], ["f_A"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(outcome.Errors[0], Does.Contain("already exists"));
            Assert.That(FileNames(quotes), Is.EqualTo(["a.md", "f_A.md"]));
        }
    }

    [Test]
    public void Apply_IdNotInMovieLog_ChangesNothing()
    {
        string quotes = MakeFolder("Quotes", "a.md");

        var outcome = UnsortedService.Apply([Req(Quotes(quotes), Path.Combine(quotes, "a.md"), "f_A")], ["f_B"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(outcome.Errors[0], Does.Contain("not in the movie log"));
            Assert.That(FileNames(quotes), Is.EqualTo(["a.md"]));
        }
    }

    [Test]
    public void Apply_SameIdTwice_ChangesNothing()
    {
        string quotes = MakeFolder("Quotes", "a.md", "b.md");

        var outcome = UnsortedService.Apply(
        [
            Req(Quotes(quotes), Path.Combine(quotes, "a.md"), "f_A"),
            Req(Quotes(quotes), Path.Combine(quotes, "b.md"), "F_A"),
        ], ["f_A"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(2));
            Assert.That(FileNames(quotes), Is.EqualTo(["a.md", "b.md"]));
        }
    }

    [Test]
    public void Apply_ProblemInOneCollection_ChangesNothingAnywhere()
    {
        string posters = MakeFolder("Posters", "0001-f_A.jpg");
        string downloads = MakeFolder("Downloads", "pic.jpg");
        string quotes = MakeFolder("Quotes", "q.md");

        var outcome = UnsortedService.Apply(
        [
            Req(Posters(posters), Path.Combine(downloads, "pic.jpg"), "f_B"),
            Req(Quotes(quotes), Path.Combine(quotes, "q.md"), "f_Unknown"),
        ], ["f_A", "f_B"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(FileNames(posters), Is.EqualTo(["0001-f_A.jpg"]));
            Assert.That(FileNames(downloads), Is.EqualTo(["pic.jpg"]));
            Assert.That(FileNames(quotes), Is.EqualTo(["q.md"]));
        }
    }

    [Test]
    public void Apply_FailureInOneCollection_DoesNotAffectOthers()
    {
        string posters = MakeFolder("Posters", "0001-f_A.jpg", "x.jpg");
        string quotes = MakeFolder("Quotes", "q.md");
        using var locked = new FileStream(Path.Combine(quotes, "q.md"), FileMode.Open, FileAccess.Read, FileShare.None);

        var outcome = UnsortedService.Apply(
        [
            Req(Posters(posters), Path.Combine(posters, "x.jpg"), "f_X"),
            Req(Quotes(quotes), Path.Combine(quotes, "q.md"), "f_Q"),
        ], ["f_A", "f_X", "f_Q"]);

        locked.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.EqualTo(1));
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(outcome.Errors[0], Does.StartWith("Quotes:"));
            Assert.That(FileNames(posters), Is.EqualTo(["0001-f_A.jpg", "0002-f_X.jpg"]));
            Assert.That(FileNames(quotes), Is.EqualTo(["q.md"]));
        }
    }

    [Test]
    public void Apply_MissingFolder_ReportsError()
    {
        var outcome = UnsortedService.Apply([Req(Quotes(PathOf("nope")), PathOf("a.md"), "f_A")], ["f_A"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Moved, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
        }
    }
}