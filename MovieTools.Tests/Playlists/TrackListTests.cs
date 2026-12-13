using MovieTools.Core.Playlists;

namespace MovieTools.Tests.Playlists;

public class TrackListTests
{
    private static List<T> Items<T>(params ReadOnlySpan<T> items) => [.. items];

    private static TrackList Make(params ReadOnlySpan<string> tracks) => new([.. tracks]);

    [Test]
    public void Constructor_SkipsDuplicatesAndBlankLines()
    {
        var list = new TrackList(["a.mp3", "A.mp3", "  ", "b.mp3"]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "b.mp3")));
            Assert.That(list.IsDirty, Is.False);
        }
    }

    [Test]
    public void Add_AppendsNewTracksAndReportsCount()
    {
        var list = Make("a.mp3");

        var result = list.Add(["b.mp3", "c.mp3"]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Added, Is.EqualTo(2));
            Assert.That(result.Duplicates, Is.Empty);
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "b.mp3", "c.mp3")));
            Assert.That(list.IsDirty, Is.True);
        }
    }

    [Test]
    public void Add_ReportsTracksThatAreAlreadyInTheList()
    {
        var list = Make("a.mp3");

        var result = list.Add(["A.MP3", "b.mp3", "B.mp3", " "]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Added, Is.EqualTo(1));
            Assert.That(result.Duplicates, Is.EqualTo(Items("A.MP3")));
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "b.mp3")));
        }
    }

    [Test]
    public void AddThenRemoveSameTrack_IsNotDirty()
    {
        var list = Make("a.mp3");

        list.Add(["b.mp3"]);
        list.Remove([1]);

        Assert.That(list.IsDirty, Is.False);
    }

    [Test]
    public void Remove_IgnoresInvalidAndRepeatedIndexes()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3", "d.mp3");

        list.Remove([3, 1, 1, 9, -1]);

        Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "c.mp3")));
    }

    [Test]
    public void MoveUp_SwapsWithPrevious()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3");

        var moved = list.MoveUp([2]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "c.mp3", "b.mp3")));
            Assert.That(moved, Is.EqualTo(Items(1)));
            Assert.That(list.IsDirty, Is.True);
        }
    }

    [Test]
    public void MoveUp_SeveralSeparatedTracks_MoveEachOneStep()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3", "d.mp3", "e.mp3");

        var moved = list.MoveUp([1, 3]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("b.mp3", "a.mp3", "d.mp3", "c.mp3", "e.mp3")));
            Assert.That(moved, Is.EqualTo(Items(0, 2)));
        }
    }

    [Test]
    public void MoveUp_BlockMovesTogether()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3", "d.mp3", "e.mp3");

        var moved = list.MoveUp([2, 3]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "c.mp3", "d.mp3", "b.mp3", "e.mp3")));
            Assert.That(moved, Is.EqualTo(Items(1, 2)));
        }
    }

    [Test]
    public void MoveUp_BlockAtTop_StaysInPlace()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3");

        var moved = list.MoveUp([0, 1]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "b.mp3", "c.mp3")));
            Assert.That(moved, Is.EqualTo(Items(0, 1)));
            Assert.That(list.IsDirty, Is.False);
        }
    }

    [Test]
    public void MoveDown_SeveralSeparatedTracks_MoveEachOneStep()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3", "d.mp3", "e.mp3");

        var moved = list.MoveDown([0, 2]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("b.mp3", "a.mp3", "d.mp3", "c.mp3", "e.mp3")));
            Assert.That(moved, Is.EqualTo(Items(1, 3)));
        }
    }

    [Test]
    public void MoveDown_BlockMovesTogether()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3", "d.mp3", "e.mp3");

        var moved = list.MoveDown([1, 2]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "d.mp3", "b.mp3", "c.mp3", "e.mp3")));
            Assert.That(moved, Is.EqualTo(Items(2, 3)));
        }
    }

    [Test]
    public void MoveDown_BlockAtBottom_StaysInPlace()
    {
        var list = Make("a.mp3", "b.mp3", "c.mp3");

        var moved = list.MoveDown([1, 2]);

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(list.Tracks, Is.EqualTo(Items("a.mp3", "b.mp3", "c.mp3")));
            Assert.That(moved, Is.EqualTo(Items(1, 2)));
            Assert.That(list.IsDirty, Is.False);
        }
    }

    [Test]
    public void MarkSaved_ClearsDirty()
    {
        var list = Make("a.mp3");
        list.Add(["b.mp3"]);

        list.MarkSaved();

        Assert.That(list.IsDirty, Is.False);
    }
}