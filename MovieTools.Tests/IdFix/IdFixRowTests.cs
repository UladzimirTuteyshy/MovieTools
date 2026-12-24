using MovieTools.Core.IdFix;

namespace MovieTools.Tests.IdFix;

public class IdFixRowTests
{
    private static IdFixRow Row(int? distance, bool confident) => new("Quotes", "f", "a.md", ["b.md"], distance, confident);

    [Test]
    public void ExactMatch_NeedsNoReview()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Row(0, true).NeedsReview, Is.False);
            Assert.That(Row(0, true).Hint, Is.Null);
        }
    }

    [Test]
    public void DoubtfulMatches_ExplainWhy()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Row(1, true).Hint, Does.Contain("letters"));
            Assert.That(Row(null, false).Hint, Does.StartWith("Several"));
            Assert.That(Row(null, false).NeedsReview, Is.True);
        }
    }
}