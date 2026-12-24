using MovieTools.Core.Posters;
using MovieTools.Core.Unsorted;

namespace MovieTools.Tests.Unsorted;

public class CollectionStateTests
{
    private static CollectionState State(string[] known, string[] used, params PosterFile[] numbered) =>
        new(known.ToHashSet(StringComparer.OrdinalIgnoreCase),
            used.ToHashSet(StringComparer.OrdinalIgnoreCase),
            [],
            [.. numbered],
            []);

    [Test]
    public void AvailableIds_AreKnownIdsWithoutFile_Sorted() =>
        Assert.That(State(["f_B", "f_a", "f_C"], ["F_C"]).GetAvailableIds(), Is.EqualTo(["f_a", "f_B"]));

    [Test]
    public void NextNumber_IsMaxPlusOne() =>
        Assert.That(State([], [], new PosterFile(2, "a.jpg"), new PosterFile(5, "b.jpg")).GetNextNumber(), Is.EqualTo(6));

    [Test]
    public void NextNumber_EmptyFolderStartsAtOne() =>
        Assert.That(State([], []).GetNextNumber(), Is.EqualTo(1));

    [Test]
    public void HasDuplicateNumbers_DetectsRepeats()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(State([], [], new PosterFile(1, "a.jpg"), new PosterFile(1, "b.jpg")).HasDuplicateNumbers, Is.True);
            Assert.That(State([], [], new PosterFile(1, "a.jpg"), new PosterFile(2, "b.jpg")).HasDuplicateNumbers, Is.False);
        }
    }

    [Test]
    public void HasDuplicateTails_DetectsSharedIds()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(State([], [], new PosterFile(1, "a.jpg"), new PosterFile(2, "A.jpg")).HasDuplicateTails, Is.True);
            Assert.That(State([], [], new PosterFile(1, "a.jpg"), new PosterFile(2, "b.jpg")).HasDuplicateTails, Is.False);
        }
    }

    [Test]
    public void HasGaps_DetectsMissingNumbers()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(State([], [], new PosterFile(1, "a.jpg"), new PosterFile(3, "b.jpg")).HasGaps, Is.True);
            Assert.That(State([], [], new PosterFile(1, "a.jpg"), new PosterFile(2, "b.jpg")).HasGaps, Is.False);
            Assert.That(State([], []).HasGaps, Is.False);
        }
    }
}