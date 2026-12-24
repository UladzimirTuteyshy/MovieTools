using MovieTools.Core.Files;
using MovieTools.Core.Posters;

namespace MovieTools.Tests.Posters;

public class NormalizeStatusTests
{
    [Test]
    public void Describe_ListsEverythingToFix()
    {
        var status = new NormalizeStatus(
            new SizeScan([new ResizeCandidate("a.jpg", 1, 1)], ["b.jpg"]), [new FileRename("a", "b")])
        {
            ToConvert = 2,
            NameTaken = 1,
            UnreadableToConvert = 1
        };

        using (Assert.EnterMultipleScope())
        {
            Assert.That(status.DescribeSizes(),
                Is.EqualTo("To convert: 2 · Name taken: 1 · To resize: 1 · Unreadable: 2"));
            Assert.That(status.DescribeNumbering(), Is.EqualTo("To renumber: 1"));
            Assert.That(status.HasSizeProblem, Is.True);
        }
    }

    [Test]
    public void Describe_NothingToFix_IsEmpty()
    {
        var status = new NormalizeStatus(new SizeScan([], []), []);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(status.DescribeSizes(), Is.Empty);
            Assert.That(status.DescribeNumbering(), Is.Empty);
            Assert.That(status.HasSizeProblem, Is.False);
            Assert.That(new NormalizeResult([], []).Describe(), Is.EqualTo("Nothing to fix"));
        }
    }

    [Test]
    public void ResultDescribe_CountsEachKind()
    {
        var result = new NormalizeResult(["line"], [new FileRename("a", "b")]) { Converted = 1 };

        Assert.That(result.Describe(), Is.EqualTo("1 converted, 1 resized, 1 renamed"));
    }
}