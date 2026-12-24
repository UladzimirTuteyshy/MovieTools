using MovieTools.Core.Collections;
using MovieTools.Core.IdFix;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.IdFix;

public class IdFixServiceTests : TempDirTests
{
    [Test]
    public void Build_CollectsConfidentRowsAndCountsFilesWithoutMatch()
    {
        string posters = MakeFolder("Posters", "0001-f_Елки_2010.jpg", "0002-f_B_2000.jpg");
        string quotes = MakeFolder("Quotes", "f_Gladiater_2000.md", "cover.md", "f_B_2000.md");

        var report = IdFixService.Build(
            [new("Posters", posters, CollectionNaming.Posters), new("Quotes", quotes, CollectionNaming.Quotes)],
            ["f_Ёлки_2010", "f_Gladiator_2000", "f_B_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Rows.Select(r => (r.Collection, r.OldName, r.NewNames[0], r.Confident)),
                Is.EqualTo(
                [
                    ("Posters", "0001-f_Елки_2010.jpg", "0001-f_Ёлки_2010.jpg", true),
                    ("Quotes", "f_Gladiater_2000.md", "f_Gladiator_2000.md", true),
                ]));
            Assert.That(report.Rows.Select(r => r.Distance), Is.EqualTo(new int?[] { 0, 1 }));
            Assert.That(report.NoMatch, Is.EqualTo(1));
            Assert.That(report.Skipped, Is.Empty);
        }
    }

    [Test]
    public void Build_AmbiguousFile_BecomesRowWithoutCheck()
    {
        string quotes = MakeFolder("Quotes", "f_Abcf_2000.md");

        var report = IdFixService.Build(
            [new("Quotes", quotes, CollectionNaming.Quotes)], ["f_Abcd_2000", "f_Abce_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Rows, Has.Count.EqualTo(1));
            Assert.That(report.Rows[0].Confident, Is.False);
            Assert.That(report.Rows[0].Distance, Is.Null);
            Assert.That(report.Rows[0].NewNames, Is.EquivalentTo(["f_Abcd_2000.md", "f_Abce_2000.md"]));
        }
    }

    [Test]
    public void Build_MissingFolder_IsSkipped()
    {
        var report = IdFixService.Build(
            [new("Quotes", PathOf("nope"), CollectionNaming.Quotes)], ["f_A_2000"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(report.Skipped, Is.EqualTo(["Quotes"]));
            Assert.That(report.Rows, Is.Empty);
        }
    }

    [Test]
    public void Build_EmptyFolderPath_IsSkipped()
    {
        var report = IdFixService.Build([new("Quotes", "", CollectionNaming.Quotes)], ["f_A_2000"]);

        Assert.That(report.Skipped, Is.EqualTo(["Quotes"]));
    }

    [Test]
    public void Apply_RenamesFilesInEachCollection()
    {
        string posters = MakeFolder("Posters", "0001-a.jpg");
        string quotes = MakeFolder("Quotes", "q.md");

        var outcome = IdFixService.Apply(
        [
            new("Posters", posters, "0001-a.jpg", "0001-b.jpg"),
            new("Quotes", quotes, "q.md", "r.md"),
        ]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.EqualTo(2));
            Assert.That(outcome.Errors, Is.Empty);
            Assert.That(FileNames(posters), Is.EqualTo(["0001-b.jpg"]));
            Assert.That(FileNames(quotes), Is.EqualTo(["r.md"]));
        }
    }

    [Test]
    public void Apply_NoChanges_DoesNothing()
    {
        var outcome = IdFixService.Apply([]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.Zero);
            Assert.That(outcome.Errors, Is.Empty);
        }
    }

    [Test]
    public void Apply_SameNewNameTwice_ReportsErrorAndChangesNothing()
    {
        string quotes = MakeFolder("Quotes", "a.md", "b.md");

        var outcome = IdFixService.Apply(
        [
            new("Quotes", quotes, "a.md", "x.md"),
            new("Quotes", quotes, "b.md", "X.md"),
        ]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(outcome.Errors[0], Does.Contain("same name"));
            Assert.That(FileNames(quotes), Is.EqualTo(["a.md", "b.md"]));
        }
    }

    [Test]
    public void Apply_ExistingTarget_ReportsErrorAndChangesNothing()
    {
        string quotes = MakeFolder("Quotes", "a.md", "b.md");

        var outcome = IdFixService.Apply([new("Quotes", quotes, "a.md", "b.md")]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(FileNames(quotes), Is.EqualTo(["a.md", "b.md"]));
        }
    }

    [Test]
    public void Apply_FailureInOneCollection_DoesNotAffectOthers()
    {
        string posters = MakeFolder("Posters", "0001-a.jpg");
        string quotes = MakeFolder("Quotes", "q.md");
        using var locked = new FileStream(
            Path.Combine(quotes, "q.md"), FileMode.Open, FileAccess.Read, FileShare.None);

        var outcome = IdFixService.Apply(
        [
            new("Posters", posters, "0001-a.jpg", "0001-b.jpg"),
            new("Quotes", quotes, "q.md", "r.md"),
        ]);

        locked.Dispose();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.EqualTo(1));
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(outcome.Errors[0], Does.StartWith("Quotes:"));
            Assert.That(FileNames(posters), Is.EqualTo(["0001-b.jpg"]));
            Assert.That(FileNames(quotes), Is.EqualTo(["q.md"]));
        }
    }
}