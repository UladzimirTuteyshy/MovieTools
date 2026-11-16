using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class MoveTableValidatorTests
{
    private static readonly IReadOnlySet<int> Existing = new HashSet<int>(Enumerable.Range(1, 10));

    private static MoveTableCheck Check(params (string? From, string? To)[] rows) =>
        MoveTableValidator.Check([.. rows.Select(r => new RowInput(r.From, r.To))], Existing);

    [Test]
    public void ValidRow_IsOkAndProducesMove()
    {
        var check = Check(("6", "3"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Rows[0].From.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.Moves, Is.EqualTo([new PosterMove(6, 3)]));
        }
    }

    [Test]
    public void BlankRows_AreIgnored()
    {
        var check = Check(("", ""), (null, null), ("  ", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Moves, Is.Empty);
        }
    }

    [Test]
    public void MissingCell_IsErrorOnlyInThatCell()
    {
        var check = Check(("6", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].From.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.Rows[0].To.State, Is.EqualTo(CellState.Error));
            Assert.That(check.HasErrors, Is.True);
        }
    }

    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("-3")]
    [TestCase("+5")]
    [TestCase("1.5")]
    [TestCase("99999999999")]
    public void NotAPositiveWholeNumber_IsError(string text)
    {
        var check = Check((text, "3"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].From.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Moves, Is.Empty);
        }
    }

    [Test]
    public void UnknownFrom_IsError()
    {
        var check = Check(("99", "3"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].From.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[0].From.Message, Does.Contain("No poster"));
        }
    }

    [Test]
    public void LeadingZerosAndSpaces_AreAccepted()
    {
        var check = Check((" 0006 ", "03"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Moves, Is.EqualTo([new PosterMove(6, 3)]));
        }
    }

    [Test]
    public void ToBeyondLast_IsAllowed()
    {
        var check = Check(("6", "500"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Moves, Is.EqualTo([new PosterMove(6, 500)]));
        }
    }

    [Test]
    public void SamePosterTwoPlaces_IsError()
    {
        var check = Check(("6", "3"), ("6", "8"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].From.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[1].From.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Moves, Is.Empty);
        }
    }

    [Test]
    public void IdenticalRows_AreWarningsAndCollapse()
    {
        var check = Check(("6", "3"), ("6", "3"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Rows.All(r => r.From.State == CellState.Warning && r.To.State == CellState.Warning), Is.True);
            Assert.That(check.Moves, Has.Count.EqualTo(1));
        }
    }

    [Test]
    public void FromEqualsTo_IsWarningWithoutMove()
    {
        var check = Check(("7", "7"));

        Assert.Multiple(() =>
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Rows[0].From.State, Is.EqualTo(CellState.Warning));
            Assert.That(check.Moves, Is.Empty);
        });
    }

    [Test]
    public void ErrorInOneRow_DoesNotRemoveOtherMoves()
    {
        var check = Check(("6", "3"), ("99", "1"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.True);
            Assert.That(check.Moves, Is.EqualTo([new PosterMove(6, 3)]));
        }
    }

    [Test]
    public void SeveralPostersToSamePlace_IsFine()
    {
        var check = Check(("9", "13"), ("10", "13"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Moves, Has.Count.EqualTo(2));
        }
    }

    [Test]
    public void MutualNeighbourSwap_SecondRowIsWarning()
    {
        var check = Check(("7", "8"), ("8", "7"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Rows[0].From.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.Rows[1].From.State, Is.EqualTo(CellState.Warning));
        }
    }

    [Test]
    public void MutualSwapOfDistantPosters_IsNotFlagged()
    {
        var check = Check(("5", "8"), ("8", "5"));

        Assert.That(check.Rows.All(r => r.From.State == CellState.Ok && r.To.State == CellState.Ok), Is.True);
    }
}