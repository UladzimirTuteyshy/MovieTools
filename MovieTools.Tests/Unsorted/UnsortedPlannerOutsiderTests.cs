using MovieTools.Core.Collections;
using MovieTools.Core.Posters;
using MovieTools.Core.Unsorted;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Unsorted;

public class UnsortedPlannerOutsiderTests : TempDirTests
{
    private CollectionSource Posters() => new("Posters", Dir, CollectionNaming.Posters);

    private static HashSet<string> Set(IEnumerable<string> items) => new(items, StringComparer.OrdinalIgnoreCase);

    private static UnsortedPlan PlanFor(CollectionSource source, CollectionState state, string path, string id) =>
        UnsortedPlanner.Plan(
            [new UnsortedRequest(source, path, id)],
            new Dictionary<string, CollectionState> { [source.Name] = state });

    [Test]
    public void Plan_NumberedPosterFromAnotherFolder_GetsTheNextFreeNumber()
    {
        var state = new CollectionState(
            KnownIds: Set(["f_A_2000", "f_B_2001", "f_C_2002"]),
            UsedIds: Set(["f_A_2000", "f_B_2001"]),
            FileNames: Set(["0001-f_A_2000.jpg", "0002-f_B_2001.jpg"]),
            NumberedPosters: [new PosterFile(1, "f_A_2000.jpg"), new PosterFile(2, "f_B_2001.jpg")],
            UnnumberedPosters: []);
        string outside = Path.Combine(Path.GetTempPath(), "SomewhereElse", "0002-whatever.jpg");

        var plan = PlanFor(Posters(), state, outside, "f_C_2002");

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(plan.Items[0].NewName, Is.EqualTo("0003-f_C_2002.jpg"));
            Assert.That(plan.Items[0].PosterNumber, Is.EqualTo(3));
        }
    }

    [Test]
    public void Plan_NumberedPosterInsideTheFolder_KeepsItsNumber()
    {
        var state = new CollectionState(
            KnownIds: Set(["f_A_2000", "f_B_2001"]),
            UsedIds: Set(["f_A_2000", "wrong"]),
            FileNames: Set(["0001-f_A_2000.jpg", "0002-wrong.jpg"]),
            NumberedPosters: [new PosterFile(1, "f_A_2000.jpg"), new PosterFile(2, "wrong.jpg")],
            UnnumberedPosters: []);

        var plan = PlanFor(Posters(), state, Path.Combine(Dir, "0002-wrong.jpg"), "f_B_2001");

        using var scope = Assert.EnterMultipleScope();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(plan.Items[0].NewName, Is.EqualTo("0002-f_B_2001.jpg"));
            Assert.That(plan.Items[0].PosterNumber, Is.EqualTo(2));
        }
    }
}