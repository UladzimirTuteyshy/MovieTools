using MovieTools.Core.IdFix;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.IdFix;

public class IdFixUndoTests : TempDirTests
{
    private IdFixJournal Journal => new(PathOf("last_fix.json"));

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

    [Test]
    public void Apply_RecordsDoneChangesInJournal()
    {
        string quotes = Make("Quotes", "a.md");
        IdFixChange[] changes = [new("Quotes", quotes, "a.md", "b.md")];

        var outcome = IdFixService.Apply(changes, Journal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.EqualTo(1));
            Assert.That(Journal.Load(), Is.EqualTo(changes));
        }
    }

    [Test]
    public void Apply_NothingRenamed_KeepsPreviousJournal()
    {
        string quotes = Make("Quotes", "a.md", "c.md");
        IdFixChange first = new("Quotes", quotes, "a.md", "b.md");
        IdFixService.Apply([first], Journal);

        var outcome = IdFixService.Apply([new IdFixChange("Quotes", quotes, "c.md", "b.md")], Journal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.Zero);
            Assert.That(Journal.Load(), Is.EqualTo([first]));
        }
    }

    [Test]
    public void Apply_NewBatch_ReplacesPreviousJournal()
    {
        string quotes = Make("Quotes", "a.md", "c.md");
        IdFixService.Apply([new IdFixChange("Quotes", quotes, "a.md", "b.md")], Journal);
        IdFixChange second = new("Quotes", quotes, "c.md", "d.md");

        IdFixService.Apply([second], Journal);

        Assert.That(Journal.Load(), Is.EqualTo([second]));
    }

    [Test]
    public void Apply_JournalCannotBeSaved_StillRenamesAndReportsError()
    {
        string quotes = Make("Quotes", "a.md");
        File.WriteAllBytes(PathOf("blocker"), []);
        var journal = new IdFixJournal(Path.Combine(PathOf("blocker"), "last_fix.json"));

        var outcome = IdFixService.Apply([new IdFixChange("Quotes", quotes, "a.md", "b.md")], journal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.EqualTo(1));
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(outcome.Errors[0], Does.Contain("undo history"));
            Assert.That(Names(quotes), Is.EqualTo(["b.md"]));
        }
    }

    [Test]
    public void Undo_RestoresOldNamesAndClearsJournal()
    {
        string posters = Make("Posters", "0001-a.jpg");
        string quotes = Make("Quotes", "q.md");
        IdFixService.Apply(
        [
            new IdFixChange("Posters", posters, "0001-a.jpg", "0001-b.jpg"),
            new IdFixChange("Quotes", quotes, "q.md", "r.md"),
        ], Journal);

        var outcome = IdFixService.Undo(Journal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.EqualTo(2));
            Assert.That(outcome.Errors, Is.Empty);
            Assert.That(Names(posters), Is.EqualTo(["0001-a.jpg"]));
            Assert.That(Names(quotes), Is.EqualTo(["q.md"]));
            Assert.That(Journal.HasEntries, Is.False);
        }
    }

    [Test]
    public void Undo_FileChangedSince_ReportsErrorAndKeepsEntry()
    {
        string quotes = Make("Quotes", "a.md");
        IdFixChange change = new("Quotes", quotes, "a.md", "b.md");
        IdFixService.Apply([change], Journal);
        File.Delete(Path.Combine(quotes, "b.md"));

        var outcome = IdFixService.Undo(Journal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.Zero);
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(Journal.Load(), Is.EqualTo([change]));
        }
    }

    [Test]
    public void Undo_PartialSuccess_KeepsOnlyFailedEntries()
    {
        string posters = Make("Posters", "0001-a.jpg");
        string quotes = Make("Quotes", "q.md");
        IdFixChange poster = new("Posters", posters, "0001-a.jpg", "0001-b.jpg");
        IdFixChange quote = new("Quotes", quotes, "q.md", "r.md");
        IdFixService.Apply([poster, quote], Journal);
        File.Delete(Path.Combine(quotes, "r.md"));

        var outcome = IdFixService.Undo(Journal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.EqualTo(1));
            Assert.That(outcome.Errors, Has.Count.EqualTo(1));
            Assert.That(Names(posters), Is.EqualTo(["0001-a.jpg"]));
            Assert.That(Journal.Load(), Is.EqualTo([quote]));
        }
    }

    [Test]
    public void Undo_NoHistory_DoesNothing()
    {
        var outcome = IdFixService.Undo(Journal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(outcome.Renamed, Is.Zero);
            Assert.That(outcome.Errors, Is.Empty);
        }
    }
}