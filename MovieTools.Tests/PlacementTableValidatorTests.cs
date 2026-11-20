using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class PlacementTableValidatorTests
{
    private static readonly IReadOnlySet<int> Existing = new HashSet<int>(Enumerable.Range(1, 15));

    private static PlacementTableCheck Check(params (string? Poster, string? Before, string? After)[] rows) =>
        PlacementTableValidator.Check(
            [.. rows.Select(r => new PlacementRowInput(r.Poster, r.Before, r.After))], Existing);

    private static bool AllOk(PlacementTableCheck check) =>
        check.Rows.All(r => r.Poster.State == CellState.Ok
                         && r.Before.State == CellState.Ok
                         && r.After.State == CellState.Ok);

    [Test]
    public void ValidBeforeRow_ProducesPlacement()
    {
        var check = Check(("6", "3", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Placements, Is.EqualTo([new PosterPlacement(6, Placement.Before, 3)]));
        }
    }

    [Test]
    public void ValidAfterRow_ProducesPlacement()
    {
        var check = Check(("6", "", "3"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Placements, Is.EqualTo([new PosterPlacement(6, Placement.After, 3)]));
        }
    }

    [Test]
    public void BlankRows_AreIgnored()
    {
        var check = Check(("", "", ""), (null, null, null), ("  ", "", " "));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Placements, Is.Empty);
        }
    }

    [Test]
    public void MissingPoster_IsErrorOnlyInThatCell()
    {
        var check = Check(("", "3", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].Poster.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[0].Before.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.HasErrors, Is.True);
        }
    }

    [Test]
    public void NeitherBeforeNorAfter_IsErrorOnBothCells()
    {
        var check = Check(("6", "", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].Poster.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.Rows[0].Before.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[0].After.State, Is.EqualTo(CellState.Error));
        }
    }

    [Test]
    public void BothBeforeAndAfter_IsErrorOnBothCells()
    {
        var check = Check(("6", "3", "4"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].Before.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[0].After.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Placements, Is.Empty);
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
        var check = Check((text, "3", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].Poster.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Placements, Is.Empty);
        }
    }

    [Test]
    public void UnknownPoster_IsError()
    {
        var check = Check(("99", "3", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].Poster.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[0].Poster.Message, Does.Contain("No poster"));
        }
    }

    [Test]
    public void UnknownAnchor_IsError()
    {
        var check = Check(("6", "99", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].Before.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[0].Poster.State, Is.EqualTo(CellState.Ok));
        }
    }

    [Test]
    public void LeadingZerosAndSpaces_AreAccepted()
    {
        var check = Check((" 0006 ", "", "03"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Placements, Is.EqualTo([new PosterPlacement(6, Placement.After, 3)]));
        }
    }

    [Test]
    public void PosterNextToItself_IsError()
    {
        var check = Check(("6", "6", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[0].Before.State, Is.EqualTo(CellState.Error));
            Assert.That(check.Rows[0].Before.Message, Does.Contain("itself"));
        }
    }

    [Test]
    public void SamePosterTwice_EarlierRowIsWarning()
    {
        var check = Check(("2", "", "5"), ("2", "", "8"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Rows[0].Poster.State, Is.EqualTo(CellState.Warning));
            Assert.That(check.Rows[0].Poster.Message, Does.Contain("row 2"));
            Assert.That(check.Rows[1].Poster.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.Placements, Has.Count.EqualTo(2));
        }
    }

    [Test]
    public void MovingAnchorLater_IsWarningOnTheMovingRow()
    {
        var check = Check(("4", "", "5"), ("5", "", "10"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Rows[0].Poster.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.Rows[1].Poster.State, Is.EqualTo(CellState.Warning));
            Assert.That(check.Rows[1].Poster.Message, Does.Contain("leaves 4 behind"));
        }
    }

    [Test]
    public void MovingAnchorFirst_HasNoWarnings()
    {
        var check = Check(("5", "", "10"), ("4", "", "5"));

        Assert.That(AllOk(check), Is.True);
    }

    [Test]
    public void UserExample_HasNoWarnings()
    {
        var check = Check(("3", "8", ""), ("2", "3", ""), ("14", "", "12"), ("13", "", "15"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(AllOk(check), Is.True);
            Assert.That(check.Placements, Has.Count.EqualTo(4));
        }
    }

    [Test]
    public void Chain_HasNoWarnings()
    {
        var check = Check(("7", "", "3"), ("10", "", "7"), ("8", "", "10"));

        Assert.That(AllOk(check), Is.True);
    }

    [Test]
    public void ErrorInOneRow_KeepsOtherPlacements()
    {
        var check = Check(("6", "", "3"), ("99", "", "1"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.True);
            Assert.That(check.Placements, Is.EqualTo([new PosterPlacement(6, Placement.After, 3)]));
        }
    }

    [Test]
    public void WarningsDoNotBlock()
    {
        var check = Check(("4", "", "5"), ("5", "", "10"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Placements, Has.Count.EqualTo(2));
        }
    }

    [Test]
    public void IdenticalRows_AreWarningsInAllCells()
    {
        var check = Check(("1", "2", ""), ("1", "2", ""));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.HasErrors, Is.False);
            Assert.That(check.Rows.All(r => r.Poster.State == CellState.Warning
                                         && r.Before.State == CellState.Warning
                                         && r.After.State == CellState.Warning), Is.True);
            Assert.That(check.Rows[0].Poster.Message, Is.EqualTo("Duplicate row."));
        }
    }

    [Test]
    public void SamePosterDifferentPlace_IsNotADuplicate()
    {
        var check = Check(("1", "2", ""), ("1", "", "5"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(check.Rows[1].Before.State, Is.EqualTo(CellState.Ok));
            Assert.That(check.Rows[0].Poster.Message, Does.Contain("moved again"));
        }
    }
}