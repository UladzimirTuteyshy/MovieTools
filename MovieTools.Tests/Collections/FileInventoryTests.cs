using MovieTools.Core.Collections;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Collections;

public class FileInventoryTests : TempDirTests
{
    private CollectionSource Quotes() => new("Quotes", Dir, CollectionNaming.Quotes);

    private static List<T> Items<T>(params ReadOnlySpan<T> items) => [.. items];

    private static int Lines(string path) => File.ReadAllLines(path).Length;

    [Test]
    public void Read_ReturnsOnlyFilesOfKnownIds_SortedById()
    {
        File.WriteAllText(PathOf("f_B_2001.md"), "1\n2");
        File.WriteAllText(PathOf("f_A_2000.md"), "1");
        File.WriteAllText(PathOf("f_Other_1999.md"), "1");

        var entries = new FileInventory(Lines).Read(Quotes(), ["f_B_2001", "f_A_2000", "f_Missing_2002"]);

        Assert.That(entries, Is.EqualTo(Items(new FileEntry("f_A_2000", 1), new FileEntry("f_B_2001", 2))));
    }

    [Test]
    public void Read_IgnoresFilesWithOtherExtensions()
    {
        File.WriteAllText(PathOf("f_A_2000.txt"), "1");
        Touch("f_A_2000.m3u8");

        Assert.That(new FileInventory(Lines).Read(Quotes(), ["f_A_2000"]), Is.Empty);
    }

    [Test]
    public void Read_UsesTheSpellingOfTheIdList()
    {
        File.WriteAllText(PathOf("f_a_2000.md"), "1");

        var entries = new FileInventory(Lines).Read(Quotes(), ["F_A_2000"]);

        Assert.That(entries.Select(entry => entry.Id), Is.EqualTo(Items("F_A_2000")));
    }

    [Test]
    public void Read_CountsAnUnchangedFileOnlyOnce()
    {
        File.WriteAllText(PathOf("f_A_2000.md"), "1\n2");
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
    public void Read_CountsAgainWhenTheFileChanges()
    {
        string path = PathOf("f_A_2000.md");
        File.WriteAllText(path, "1");
        var inventory = new FileInventory(Lines);
        inventory.Read(Quotes(), ["f_A_2000"]);

        File.WriteAllText(path, "1\n2\n3");
        var entries = inventory.Read(Quotes(), ["f_A_2000"]);

        Assert.That(entries[0].Count, Is.EqualTo(3));
    }

    [Test]
    public void Read_UnreadableFile_HasCountMinusOne()
    {
        string path = PathOf("f_A_2000.md");
        File.WriteAllText(path, "1");
        using var locked = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);

        var entries = new FileInventory(Lines).Read(Quotes(), ["f_A_2000"]);

        Assert.That(entries[0].Count, Is.EqualTo(FileInventory.Unreadable));
    }
}