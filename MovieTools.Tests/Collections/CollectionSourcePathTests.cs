using MovieTools.Core.Collections;

namespace MovieTools.Tests.Collections;

public class CollectionSourcePathTests
{
    [Test]
    public void PathOf_JoinsFolderIdAndExtension() =>
        Assert.That(new CollectionSource("Quotes", "folder", CollectionNaming.Quotes).PathOf("f_A_2000"),
            Is.EqualTo(Path.Combine("folder", "f_A_2000.md")));
}