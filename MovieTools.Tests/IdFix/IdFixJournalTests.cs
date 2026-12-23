using MovieTools.Core.IdFix;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.IdFix;

public class IdFixJournalTests : TempDirTests
{
    private IdFixJournal Journal => new(PathOf("last_fix.json"));

    private static IdFixChange Change(string name) =>
        new("Posters", @"D:\Фильмы\Постеры", name, name + ".new");

    [Test]
    public void Load_NoFile_ReturnsEmpty()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Journal.Load(), Is.Empty);
            Assert.That(Journal.HasEntries, Is.False);
        }
    }

    [Test]
    public void SaveThenLoad_RoundTrips()
    {
        IdFixChange[] changes = [Change("0001-f_Елки_2010.jpg"), Change("0002-f_B_2000.jpg")];

        Journal.Save(changes);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Journal.Load(), Is.EqualTo(changes));
            Assert.That(Journal.HasEntries, Is.True);
        }
    }

    [Test]
    public void Save_ReplacesPreviousBatch()
    {
        Journal.Save([Change("a")]);
        Journal.Save([Change("b")]);

        Assert.That(Journal.Load(), Is.EqualTo([Change("b")]));
    }

    [Test]
    public void Save_Empty_RemovesFile()
    {
        Journal.Save([Change("a")]);

        Journal.Save([]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(File.Exists(PathOf("last_fix.json")), Is.False);
            Assert.That(Journal.HasEntries, Is.False);
        }
    }

    [Test]
    public void Save_Empty_WithoutFile_DoesNothing() =>
        Assert.DoesNotThrow(() => Journal.Save([]));

    [Test]
    public void Save_LeavesNoTempFile()
    {
        Journal.Save([Change("a")]);

        Assert.That(FileNames(), Is.EqualTo(["last_fix.json"]));
    }

    [Test]
    public void Save_CreatesMissingDirectory()
    {
        var journal = new IdFixJournal(PathOf(Path.Combine("nested", "last_fix.json")));

        journal.Save([Change("a")]);

        Assert.That(journal.Load(), Is.EqualTo([Change("a")]));
    }

    [Test]
    public void Load_BrokenFile_ReturnsEmpty()
    {
        File.WriteAllText(PathOf("last_fix.json"), "{ not json");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Journal.Load(), Is.Empty);
            Assert.That(Journal.HasEntries, Is.False);
        }
    }

    [Test]
    public void Clear_RemovesFile()
    {
        Journal.Save([Change("a")]);

        Journal.Clear();

        Assert.That(File.Exists(PathOf("last_fix.json")), Is.False);
    }

    [Test]
    public void HasEntries_LockedFile_IsFalse()
    {
        Journal.Save([Change("a")]);
        using var hold = new FileStream(PathOf("last_fix.json"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.That(Journal.HasEntries, Is.False);
    }
}