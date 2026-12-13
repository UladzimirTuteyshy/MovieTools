using MovieTools.Core.Files;
using MovieTools.Core.Posters;

namespace MovieTools.Tests.Posters;

public class PlacementReordererTests
{
    private static int[] Seq(int from, int to) => [.. Enumerable.Range(from, to - from + 1)];

    private static PosterFile Poster(int number) => new(number, $"f_{number}.jpg");

    private static List<PosterFile> Files(params int[] numbers) => [.. numbers.Select(Poster)];

    private static string[] Names(params int[] numbers) => [.. numbers.Select(n => Poster(n).FileName)];

    private static PosterPlacement Before(int poster, int anchor) => new(poster, Placement.Before, anchor);

    private static PosterPlacement After(int poster, int anchor) => new(poster, Placement.After, anchor);

    private static string Order(int[] numbers, params PosterPlacement[] rows) =>
        string.Join(",", PlacementReorderer.Reorder(Files(numbers), rows).Select(f => f.Number));

    [Test]
    public void UserExample_FourRows() =>
        Assert.That(Order(Seq(1, 15), Before(3, 8), Before(2, 3), After(14, 12), After(13, 15)),
            Is.EqualTo("1,4,5,6,7,2,3,8,9,10,11,12,14,15,13"));

    [Test]
    public void Chain_EachRowRelativeToPrevious() =>
        Assert.That(Order(Seq(1, 10), After(7, 3), After(10, 7), After(8, 10)),
            Is.EqualTo("1,2,3,7,10,8,4,5,6,9"));

    [Test]
    public void MovingAnchorLeavesNeighbourBehind() =>
        Assert.That(Order(Seq(1, 12), After(4, 5), After(5, 10)),
            Is.EqualTo("1,2,3,4,6,7,8,9,10,5,11,12"));

    [Test]
    public void OrderOfRows_MovesBlockTogether() =>
        Assert.That(Order(Seq(1, 12), After(5, 10), After(4, 5)),
            Is.EqualTo("1,2,3,6,7,8,9,10,5,4,11,12"));

    [Test]
    public void PlacedBeforeAlreadyMovedPoster() =>
        Assert.That(Order(Seq(1, 12), After(5, 10), Before(4, 5)),
            Is.EqualTo("1,2,3,6,7,8,9,10,4,5,11,12"));

    [TestCase(7, Placement.After, 8)]
    [TestCase(8, Placement.Before, 7)]
    public void Neighbours_Swap(int poster, Placement place, int anchor) =>
        Assert.That(Order(Seq(1, 10), new PosterPlacement(poster, place, anchor)),
            Is.EqualTo("1,2,3,4,5,6,8,7,9,10"));

    [Test]
    public void MoveToStart() =>
        Assert.That(Order(Seq(1, 7), Before(6, 1)), Is.EqualTo("6,1,2,3,4,5,7"));

    [Test]
    public void MoveToEnd() =>
        Assert.That(Order(Seq(1, 7), After(2, 7)), Is.EqualTo("1,3,4,5,6,7,2"));

    [Test]
    public void AlreadyThere_ChangesNothing() =>
        Assert.That(Order(Seq(1, 5), After(3, 2)), Is.EqualTo("1,2,3,4,5"));

    [Test]
    public void SamePosterTwice_LastRowWins() =>
        Assert.That(Order(Seq(1, 10), After(2, 5), After(2, 8)),
            Is.EqualTo("1,3,4,5,6,7,8,2,9,10"));

    [Test]
    public void NumberingWithGaps_Works() =>
        Assert.That(Order([1, 2, 4, 5, 6], After(1, 4)), Is.EqualTo("2,4,1,5,6"));

    [Test]
    public void UnknownPoster_Throws() =>
        Assert.Throws<ArgumentException>(() => Order(Seq(1, 10), After(99, 1)));

    [Test]
    public void UnknownAnchor_Throws() =>
        Assert.Throws<ArgumentException>(() => Order(Seq(1, 10), After(1, 99)));

    [Test]
    public void PosterNextToItself_Throws() =>
        Assert.Throws<ArgumentException>(() => Order(Seq(1, 10), After(3, 3)));

    [Test]
    public void DuplicateNumbers_Throws() =>
        Assert.Throws<InvalidOperationException>(() =>
            PlacementReorderer.Reorder([new PosterFile(1, "a.jpg"), new PosterFile(1, "b.jpg")], [After(1, 2)]));

    [Test]
    public void DuplicateTails_Throws() =>
        Assert.Throws<InvalidOperationException>(() =>
            PlacementReorderer.Reorder([new PosterFile(1, "a.jpg"), new PosterFile(2, "A.jpg")], [After(1, 2)]));

    [Test]
    public void Reorder_DoesNotModifyInput()
    {
        var files = Files(Seq(1, 5));

        PlacementReorderer.Reorder(files, [After(1, 5)]);

        Assert.That(files.Select(f => f.Number), Is.EqualTo([1, 2, 3, 4, 5]));
    }

    [Test]
    public void Plan_RenamesOnlyAffectedRange() =>
        Assert.That(PlacementReorderer.Plan(Files(Seq(1, 10)), [After(6, 8)]).Select(r => r.OldName),
            Is.EquivalentTo(Names(6, 7, 8)));

    [Test]
    public void Plan_MapsEachFileToItsNewNumber() =>
        Assert.That(PlacementReorderer.Plan(Files(Seq(1, 10)), [After(6, 8)]),
            Is.EqualTo(
            [
                new FileRename("0007-f_7.jpg", "0006-f_7.jpg"),
                new FileRename("0008-f_8.jpg", "0007-f_8.jpg"),
                new FileRename("0006-f_6.jpg", "0008-f_6.jpg"),
            ]));

    [Test]
    public void Plan_UserExample_RenamesNineFiles() =>
        Assert.That(
            PlacementReorderer.Plan(Files(Seq(1, 15)),
                [Before(3, 8), Before(2, 3), After(14, 12), After(13, 15)]).Select(r => r.OldName),
            Is.EquivalentTo(Names(2, 3, 4, 5, 6, 7, 13, 14, 15)));

    [Test]
    public void Plan_NoChange_IsEmpty() =>
        Assert.That(PlacementReorderer.Plan(Files(Seq(1, 5)), [After(3, 2)]), Is.Empty);
}