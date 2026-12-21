using DocumentFormat.OpenXml.Wordprocessing;
using MovieTools.Core.Collections;
using MovieTools.Tests.Support;

public class FileInventoryTests : TempDirTests
{
    private CollectionSource Quotes() => new("Quotes", Dir, CollectionNaming.Quotes);

    private static string[] Lines(string path) => File.ReadAllLines(path);

    private string Write(string id, params string[] lines)
    {
        string path = Path.Combine(Dir, id + ".md");
        File.WriteAllLines(path, lines);
        return path;
    }

    [Test]
    public void Read_ReturnsOnlyFilesOfKnownIds_SortedById()
    {
        Write("f_B_2001", "x", "y");
        Write("f_A_2000", "x");

        var entries = new FileInventory(Lines).Read(Quotes(), ["f_B_2001", "f_A_2000", "f_C_2002"]);

        Assert.That(entries.Select(entry => (entry.Id, entry.Count)),
            Is.EqualTo(new List<(string, int)> { ("f_A_2000", 1), ("f_B_2001", 2) }));
    }

    [Test]
    public void Read_IgnoresFilesOfOtherExtensions()
    {
        File.WriteAllText(Path.Combine(Dir, "f_A_2000.txt"), "x");

        var entries = new FileInventory(Lines).Read(Quotes(), ["f_A_2000"]);

        Assert.That(entries, Is.Empty);
    }

    [Test]
    public void Read_ExposesItemsOfEachFile()
    {
        Write("f_A_2000", "one", "two");

        var entries = new FileInventory(Lines).Read(Quotes(), ["f_A_2000"]);

        using var scope = Assert.EnterMultipleScope();
        Assert.That(entries[0].Count, Is.EqualTo(2));
        Assert.That(entries[0].Items, Is.EqualTo(["one", "two"]));
    }

    [Test]
    public void Read_ReadsUnchangedFileOnlyOnce()
    {
        Write("f_A_2000", "x");
        int calls = 0;
        var inventory = new FileInventory(path =>
        {
            calls++;
            return Lines(path);
        });

        inventory.Read(Quotes(), ["f_A_2000"]);
        inventory.Read(Quotes(), ["f_A_2000"]);

        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void Read_ReadsAgainWhenFileChanges()
    {
        string path = Write("f_A_2000", "x");
        var inventory = new FileInventory(Lines);
        inventory.Read(Quotes(), ["f_A_2000"]);

        File.WriteAllLines(path, ["x", "y", "z"]);
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddMinutes(1));

        var entries = inventory.Read(Quotes(), ["f_A_2000"]);

        Assert.That(entries[0].Count, Is.EqualTo(3));
    }

    [Test]
    public void Read_MarksLockedFileAsUnreadable()
    {
        string path = Write("f_A_2000", "x");
        using var lockStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);

        var entries = new FileInventory(Lines).Read(Quotes(), ["f_A_2000"]);

        Assert.That(entries[0].Count, Is.EqualTo(FileInventory.Unreadable));
    }
}