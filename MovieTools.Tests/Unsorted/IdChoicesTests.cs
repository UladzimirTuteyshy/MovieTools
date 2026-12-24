using MovieTools.Core.Unsorted;

namespace MovieTools.Tests.Unsorted;

public class IdChoicesTests
{
    [Test]
    public void For_HidesIdsTakenByOtherRows()
    {
        var choices = IdChoices.For(["a", "b", "c"], ["a", null, "x"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(choices[0], Is.EqualTo(["a", "b", "c"]));
            Assert.That(choices[1], Is.EqualTo(["b", "c"]));
            Assert.That(choices[2], Is.EqualTo(["b", "c", "x"]));
        }
    }

    [Test]
    public void For_SameIdInTwoRows_EachKeepsItsOwn()
    {
        var choices = IdChoices.For(["a", "b"], ["a", "A"]);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(choices[0], Is.EqualTo(["b", "a"]));
            Assert.That(choices[1], Is.EqualTo(["b", "A"]));
        }
    }
}