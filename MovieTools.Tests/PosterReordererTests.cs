using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class PosterReordererTests
{
    private static int[] Seq(int from, int to) => [.. Enumerable.Range(from, to - from + 1)];

    private static List<PosterFile> Files(params int[] numbers) =>
        [.. numbers.Select(n => new PosterFile(n, $"f_{n}.jpg"))];

    // порядок исходных номеров после перестановки, строкой "1,8,2,..."
    private static string Order(int[] numbers, params (int From, int To)[] moves) =>
        string.Join(",", PosterReorderer
            .Reorder(Files(numbers), moves.Select(m => new PosterMove(m.From, m.To)))
            .Select(f => f.Number));

    [Test]
    public void TwoMoves() =>
        Assert.That(Order(Seq(1, 8), (6, 5), (8, 2)), Is.EqualTo("1,8,2,3,4,6,5,7"));

    [Test]
    public void MissingNumberInRow() =>
        Assert.That(Order([1, 2, 4, 5, 6, 7, 8], (7, 3)), Is.EqualTo("1,2,7,4,5,6,8"));

    [Test]
    public void AnchorIsMovedAndMoveToEnd() =>
        Assert.That(Order(Seq(1, 9), (7, 6), (6, 10)), Is.EqualTo("1,2,3,4,5,7,8,9,6"));

    [Test]
    public void FifteenExample() =>
        Assert.That(Order(Seq(1, 15), (15, 3), (7, 6), (9, 12), (10, 12)),
            Is.EqualTo("1,2,15,3,4,5,7,6,8,11,12,9,10,13,14"));

    [Test]
    public void PostersStandTogether() =>
        Assert.That(Order(Seq(7, 15), (9, 11), (10, 11)), Is.EqualTo("7,8,11,9,10,12,13,14,15"));

    [Test]
    public void SamePosterTwoPlaces_Throws() =>
        Assert.Throws<ArgumentException>(() => Order(Seq(1, 8), (6, 5), (6, 8)));

    [Test]
    public void UnknownFrom_Throws() =>
        Assert.Throws<ArgumentException>(() => Order(Seq(1, 8), (20, 3)));

    [Test]
    public void IdenticalRowsCollapse() =>
        Assert.That(Order(Seq(1, 8), (6, 5), (6, 5)), Is.EqualTo("1,2,3,4,6,5,7,8"));

    [Test]
    public void FromEqualsToIsIgnored() =>
        Assert.That(Order(Seq(1, 8), (7, 7)), Is.EqualTo("1,2,3,4,5,6,7,8"));

    [Test]
    public void Plan_OnlyChangedFilesAreRenamed()
    {
        var renames = PosterReorderer.Plan(Files(1, 2, 3, 4), [new PosterMove(4, 2)]);

        Assert.That(renames.Select(r => r.New.FileName),
            Is.EqualTo(["0002-f_4.jpg", "0003-f_2.jpg", "0004-f_3.jpg"]));
    }

    // ===================== Правило Б: постер получает место постера To =====================

    [Test]
    public void MoveForward_LandsAfterTarget() =>
        Assert.That(Order(Seq(1, 10), (6, 8)), Is.EqualTo("1,2,3,4,5,7,8,6,9,10"));

    [TestCase(7, 8)]
    [TestCase(8, 7)]
    public void Neighbours_Swap(int from, int to) =>
        Assert.That(Order(Seq(1, 10), (from, to)), Is.EqualTo("1,2,3,4,5,6,8,7,9,10"));

    [Test]
    public void MutualNeighbourRows_GiveSameResultAsOneRow() =>
        Assert.That(Order(Seq(1, 10), (7, 8), (8, 7)), Is.EqualTo("1,2,3,4,5,6,8,7,9,10"));

    [Test]
    public void MutualDistantRows_ExchangePositions() =>
        Assert.That(Order(Seq(1, 10), (5, 8), (8, 5)), Is.EqualTo("1,2,3,4,8,6,7,5,9,10"));

    [Test]
    public void ForwardPastLast_GoesToEnd() =>
        Assert.That(Order(Seq(1, 10), (3, 20)), Is.EqualTo("1,2,4,5,6,7,8,9,10,3"));

    [Test]
    public void ForwardToMissingNumber_LandsBeforeNextExisting() =>
        Assert.That(Order([1, 2, 4, 5, 6], (1, 3)), Is.EqualTo("2,1,4,5,6"));

    [Test]
    public void Plan_RenamesOnlyAffectedRange()
    {
        var renames = PosterReorderer.Plan(Files(Seq(1, 10)), [new PosterMove(6, 8)]);

        Assert.That(renames.Select(r => r.Old.Number), Is.EquivalentTo([6, 7, 8]));
    }
}