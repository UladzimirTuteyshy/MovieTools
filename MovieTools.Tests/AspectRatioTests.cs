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

        Assert.That(ratio.HeightFor(1000), Is.EqualTo(1500));
        Assert.That(ratio.WidthFor(1500), Is.EqualTo(1000));
    }

    [Test]
    public void FractionalResult_RoundsAwayFromZero() =>
        Assert.That(Ratio("2:3").HeightFor(1001), Is.EqualTo(1502)); // 1501.5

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

    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(10000, true)]
    [TestCase(10001, false)]
    public void SizeLimits_Boundaries(int side, bool expected) =>
        Assert.That(SizeLimits.IsValid(side), Is.EqualTo(expected));
}