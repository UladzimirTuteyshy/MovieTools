using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class SizeLimitsTests
{
    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(10000, true)]
    [TestCase(10001, false)]
    public void IsValid_Boundaries(int side, bool expected) =>
        Assert.That(SizeLimits.IsValid(side), Is.EqualTo(expected));

    [Test]
    public void Require_ValidSide_ReturnsIt() =>
        Assert.That(SizeLimits.Require(500, "side"), Is.EqualTo(500));

    [TestCase(0)]
    [TestCase(10001)]
    public void Require_InvalidSide_Throws(int side) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SizeLimits.Require(side, nameof(side)));

    [TestCase("1", 1)]
    [TestCase("10000", 10000)]
    [TestCase("0500", 500)]
    public void Parse_ValidText_ReturnsSide(string text, int expected) =>
        Assert.That(SizeLimits.Parse(text), Is.EqualTo(expected));

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("10001")]
    [TestCase("-5")]
    [TestCase("+5")]
    [TestCase(" 5")]
    [TestCase("5.0")]
    [TestCase("99999999999")]
    public void Parse_InvalidText_ReturnsNull(string? text) =>
        Assert.That(SizeLimits.Parse(text), Is.Null);
}