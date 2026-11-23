using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class PosterSizeTests
{
    [Test]
    public void BoundaryValues_AreAccepted()
    {
        var size = new PosterSize(SizeLimits.Min, SizeLimits.Max);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(size.Width, Is.EqualTo(1));
            Assert.That(size.Height, Is.EqualTo(10000));
        }
    }

    [TestCase(0, 150)]
    [TestCase(-5, 150)]
    [TestCase(10001, 150)]
    [TestCase(100, 0)]
    [TestCase(100, 10001)]
    public void SideOutOfRange_Throws(int width, int height) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PosterSize(width, height));

    [Test]
    public void SameSides_AreEqual() =>
        Assert.That(new PosterSize(100, 150), Is.EqualTo(new PosterSize(
            100, 150)));
}