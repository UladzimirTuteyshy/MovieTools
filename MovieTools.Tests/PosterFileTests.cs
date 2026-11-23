using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class PosterFileTests
{
    [TestCase("0001-f_a.jpg", 1, "f_a.jpg")]
    [TestCase("0042-x-y.jpg", 42, "x-y.jpg")]
    [TestCase("9999-a.jpg", 9999, "a.jpg")]
    public void TryParse_ReadsNumberAndTail(string name, int number, string tail)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(PosterFile.TryParse(name, out var file), Is.True);
            Assert.That(file, Is.EqualTo(new PosterFile(number, tail)));
        }
    }

    [TestCase("")]
    [TestCase("cover.jpg")]
    [TestCase("0000-a.jpg")]
    [TestCase("001-a.jpg")]
    [TestCase("00001-a.jpg")]
    [TestCase("00a1-a.jpg")]
    [TestCase("-001-a.jpg")]
    [TestCase("+001-a.jpg")]
    [TestCase("0001a.jpg")]
    [TestCase("0001-")]
    public void TryParse_RejectsOtherNames(string name) =>
        Assert.That(PosterFile.TryParse(name, out _), Is.False);

    [Test]
    public void FileName_PadsNumberToFourDigits() =>
        Assert.That(new PosterFile(7, "f_a.jpg").FileName, Is.EqualTo("0007-f_a.jpg"));
}