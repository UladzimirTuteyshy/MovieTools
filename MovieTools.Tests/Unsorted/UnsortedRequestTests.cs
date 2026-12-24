using MovieTools.Core.Unsorted;

namespace MovieTools.Tests.Unsorted;

public class UnsortedRequestTests
{
    [TestCase(null, null)]
    [TestCase("  ", null)]
    [TestCase(" 7 ", 7)]
    [TestCase("abc", 0)]
    [TestCase("-1", 0)]
    public void ParseNumber_ReadsTheCell(string? text, int? expected) =>
        Assert.That(UnsortedRequest.ParseNumber(text), Is.EqualTo(expected));
}