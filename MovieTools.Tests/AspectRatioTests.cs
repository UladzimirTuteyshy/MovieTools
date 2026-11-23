using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class AspectRatioTests
{
    private static AspectRatio Ratio(string text)
    {
        Assert.That(AspectRatio.TryParse(text, out var ratio), Is.True);
        return ratio!;
    }

    [Test]
    public void TwoToThree_ConvertsBothWays()
    {
        var ratio = Ratio("2:3");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ratio.HeightFor(1000), Is.EqualTo(1500));
            Assert.That(ratio.WidthFor(1500), Is.EqualTo(1000));
        }
    }

    [Test]
    public void FractionalResult_RoundsAwayFromZero() =>
        Assert.That(Ratio("2:3").HeightFor(1001), Is.EqualTo(1502));

    [Test]
    public void Wide_SixteenToNine() =>
        Assert.That(Ratio("16:9").HeightFor(1600), Is.EqualTo(900));

    [Test]
    public void Square_SidesAreEqual() =>
        Assert.That(Ratio("1:1").WidthFor(777), Is.EqualTo(777));

    [TestCase("2:3", true)]
    [TestCase("16:9", true)]
    [TestCase("0:3", false)]
    [TestCase("2-3", false)]
    [TestCase("a:b", false)]
    [TestCase("2:3:4", false)]
    [TestCase("2:", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public void TryParse_AcceptsOnlyValidRatios(string? text, bool expected) =>
        Assert.That(AspectRatio.TryParse(text, out _), Is.EqualTo(expected));

    [Test]
    public void AllPresets_AreValid()
    {
        foreach (var preset in AspectRatio.Presets)
            Assert.That(AspectRatio.TryParse(preset, out _), Is.True, preset);
    }

    [TestCase("2:3", 1000, true, 1500)]
    [TestCase("2:3", 1500, false, 1000)]
    [TestCase("16:9", 1600, true, 900)]
    [TestCase("1:1", 777, true, 777)]
    [TestCase("16:9", 1, true, 1)]
    [TestCase("16:9", 1, false, 2)]
    [TestCase("2:3", 10000, true, null)]
    [TestCase("3:2", 10000, false, null)]
    [TestCase("1:16", 1, false, null)]
    public void Counterpart_ReturnsOtherSideOrNullWhenOutOfRange(string ratio, int side, bool sideIsWidth, int? expected) =>
        Assert.That(Ratio(ratio).Counterpart(side, sideIsWidth), Is.EqualTo(expected));
}