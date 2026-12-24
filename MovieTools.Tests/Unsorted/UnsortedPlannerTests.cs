using MovieTools.Core.Collections;
using MovieTools.Core.Posters;
using MovieTools.Core.Unsorted;

namespace MovieTools.Tests.Unsorted;

public class UnsortedPlannerTests
{
    private static readonly CollectionSource Quotes = new("Quotes", @"D:\Q", CollectionNaming.Quotes);
    private static readonly CollectionSource Playlists = new("Playlists", @"D:\Pl", CollectionNaming.Playlists);
    private static readonly CollectionSource Posters = new("Posters", @"D:\P", CollectionNaming.Posters);

    private static string IdOf(string fileName) => Path.GetFileNameWithoutExtension(fileName)!;

    private static CollectionState State(
        string[] known, string[]? used = null, string[]? files = null,
        PosterFile[]? numbered = null, string[]? unnumbered = null) =>
        new(known.ToHashSet(StringComparer.OrdinalIgnoreCase),
            (used ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase),
            (files ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase),
            [.. numbered ?? []],
            [.. unnumbered ?? []]);

    private static CollectionState PosterState(string[] known, PosterFile[] numbered, string[]? unnumbered = null)
    {
        string[] loose = unnumbered ?? [];
        return State(known,
            used: [.. numbered.Select(poster => IdOf(poster.Tail)), .. loose.Select(IdOf)],
            files: [.. numbered.Select(poster => poster.FileName), .. loose],
            numbered: numbered,
            unnumbered: loose);
    }

    private static UnsortedPlan Run(CollectionSource source, CollectionState state, params UnsortedRequest[] requests) =>
        UnsortedPlanner.Plan(requests, new Dictionary<string, CollectionState> { [source.Name] = state });

    private static UnsortedRequest Req(CollectionSource source, string path, string id, int? number = null) =>
        new(source, path, id, number);

    private static (string From, string To)[] Moves(UnsortedPlan plan) =>
        [.. plan.Moves.Select(move => (Path.GetFileName(move.Move.From)!, Path.GetFileName(move.Move.To)!))];

    private static readonly string[] Known = ["f_A", "f_B", "f_C", "f_D", "f_N", "f_N1", "f_N2", "f_X", "f_Y"];

    [Test]
    public void ValidRequest_GetsNameFromId()
    {
        var plan = Run(Quotes, State(["f_A_2000"]), Req(Quotes, @"D:\Q\random.md", "f_A_2000"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(plan.Items[0].NewName, Is.EqualTo("f_A_2000.md"));
            Assert.That(Moves(plan), Is.EqualTo([("random.md", "f_A_2000.md")]));
        }
    }

    [Test]
    public void IdTypedInOtherCase_UsesSpellingFromMovieLog()
    {
        var plan = Run(Quotes, State(["f_A_2000"]), Req(Quotes, @"D:\Q\x.md", "F_a_2000"));

        Assert.That(plan.Items[0].NewName, Is.EqualTo("f_A_2000.md"));
    }

    [Test]
    public void PlaylistExtensionCase_IsKept()
    {
        var plan = Run(Playlists, State(["f_A"]), Req(Playlists, @"D:\S\x.M3U8", "f_A"));

        Assert.That(plan.Items[0].NewName, Is.EqualTo("f_A.M3U8"));
    }

    [TestCase("")]
    [TestCase("bad:id")]
    public void MissingOrInvalidId_AsksToChooseFromList(string id)
    {
        var plan = Run(Quotes, State(["f_A"]), Req(Quotes, @"D:\Q\x.md", id));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.False);
            Assert.That(plan.Items[0].Problem, Is.EqualTo("Choose an id from the list."));
        }
    }

    [Test]
    public void IdNotInMovieLog_IsProblem()
    {
        var plan = Run(Quotes, State(["f_B"]), Req(Quotes, @"D:\Q\x.md", "f_A"));

        Assert.That(plan.Items[0].Problem, Is.EqualTo("This id is not in the movie log."));
    }

    [Test]
    public void IdThatAlreadyHasFile_IsProblem()
    {
        var plan = Run(Quotes, State(["f_A"], used: ["f_A"]), Req(Quotes, @"D:\Q\x.md", "f_A"));

        Assert.That(plan.Items[0].Problem, Is.EqualTo("A file with this id already exists."));
    }

    [Test]
    public void SameIdForTwoFiles_FlagsBoth()
    {
        var plan = Run(Quotes, State(["f_A"]),
            Req(Quotes, @"D:\Q\a.md", "f_A"), Req(Quotes, @"D:\Q\b.md", "F_A"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Items.Select(item => item.Problem),
                Is.EqualTo(["The same id is chosen for another file.", "The same id is chosen for another file."]));
            Assert.That(plan.Moves, Is.Empty);
        }
    }

    [Test]
    public void WrongExtension_IsProblem()
    {
        var plan = Run(Quotes, State(["f_A"]), Req(Quotes, @"D:\Q\x.txt", "f_A"));

        Assert.That(plan.Items[0].Problem, Is.EqualTo("This is not a .md file."));
    }

    [Test]
    public void NumberForQuote_IsProblem()
    {
        var plan = Run(Quotes, State(["f_A"]), Req(Quotes, @"D:\Q\x.md", "f_A", 3));

        Assert.That(plan.Items[0].Problem, Is.EqualTo("Numbers are only used for posters."));
    }

    [Test]
    public void TargetNameTakenOnDisk_IsProblem()
    {
        var plan = Run(Quotes, State(["f_A"], files: ["f_A.md"]), Req(Quotes, @"D:\Q\x.md", "f_A"));

        Assert.That(plan.Items[0].Problem, Is.EqualTo("A file named f_A.md already exists."));
    }

    [Test]
    public void OneProblemBlocksTheWholePlan()
    {
        var plan = Run(Quotes, State(["f_A"]),
            Req(Quotes, @"D:\Q\a.md", "f_A"), Req(Quotes, @"D:\Q\b.md", "f_Z"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Items[0].IsValid, Is.True);
            Assert.That(plan.Items[1].IsValid, Is.False);
            Assert.That(plan.IsValid, Is.False);
            Assert.That(plan.Moves, Is.Empty);
        }
    }

    [Test]
    public void FolderWithoutState_IsProblem()
    {
        var plan = UnsortedPlanner.Plan(
            [Req(Quotes, @"D:\Q\a.md", "f_A")], new Dictionary<string, CollectionState>());

        Assert.That(plan.Items[0].Problem, Is.EqualTo("The folder could not be read."));
    }

    [Test]
    public void Poster_NewFileGetsNextNumber()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_B.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\pic.jpg", "f_C"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Items[0].NewName, Is.EqualTo("0003-f_C.jpg"));
            Assert.That(plan.Items[0].PosterNumber, Is.EqualTo(3));
            Assert.That(Moves(plan), Is.EqualTo([("pic.jpg", "0003-f_C.jpg")]));
        }
    }

    [Test]
    public void Poster_NewFilesAreNumberedInRowOrder()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg")]);

        var plan = Run(Posters, state,
            Req(Posters, @"D:\Downloads\a.jpg", "f_C"), Req(Posters, @"D:\P\b.jpg", "f_D"));

        Assert.That(plan.Items.Select(item => item.NewName), Is.EqualTo(["0002-f_C.jpg", "0003-f_D.jpg"]));
    }

    [Test]
    public void Poster_NumberedFileKeepsItsNumber()
    {
        var state = PosterState(Known, [new(1, "x.jpg"), new(2, "old.jpg")]);

        var plan = Run(Posters, state,
            Req(Posters, @"D:\P\0002-old.jpg", "f_A"), Req(Posters, @"D:\Downloads\n.jpg", "f_B"));

        Assert.That(plan.Items.Select(item => item.NewName), Is.EqualTo(["0002-f_A.jpg", "0003-f_B.jpg"]));
    }

    [Test]
    public void Poster_AppendMode_IgnoresGapsAndUnnumberedFiles()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(5, "f_B.jpg")], ["random.jpg"]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\n.jpg", "f_C"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(plan.Items[0].NewName, Is.EqualTo("0006-f_C.jpg"));
        }
    }

    [Test]
    public void Poster_TypedNumber_InsertsAndShiftsOthers()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_B.jpg"), new(3, "f_C.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\n.jpg", "f_N", 2));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(plan.Items[0].NewName, Is.EqualTo("0002-f_N.jpg"));
            Assert.That(Moves(plan), Is.EqualTo(
            [
                ("n.jpg", "0002-f_N.jpg"),
                ("0002-f_B.jpg", "0003-f_B.jpg"),
                ("0003-f_C.jpg", "0004-f_C.jpg"),
            ]));
        }
    }

    [Test]
    public void Poster_TwoTypedNumbers_AreFinalPositions()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_B.jpg"), new(3, "f_C.jpg")]);

        var plan = Run(Posters, state,
            Req(Posters, @"D:\Downloads\n1.jpg", "f_N1", 2), Req(Posters, @"D:\Downloads\n2.jpg", "f_N2", 4));

        Assert.That(Moves(plan), Is.EqualTo(
        [
            ("n1.jpg", "0002-f_N1.jpg"),
            ("0002-f_B.jpg", "0003-f_B.jpg"),
            ("n2.jpg", "0004-f_N2.jpg"),
            ("0003-f_C.jpg", "0005-f_C.jpg"),
        ]));
    }

    [Test]
    public void Poster_TypedAndAutoNumbers_AutoGoesToTheEnd()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_B.jpg")]);

        var plan = Run(Posters, state,
            Req(Posters, @"D:\Downloads\x.jpg", "f_X", 1), Req(Posters, @"D:\Downloads\y.jpg", "f_Y"));

        Assert.That(Moves(plan), Is.EqualTo(
        [
            ("x.jpg", "0001-f_X.jpg"),
            ("0001-f_A.jpg", "0002-f_A.jpg"),
            ("0002-f_B.jpg", "0003-f_B.jpg"),
            ("y.jpg", "0004-f_Y.jpg"),
        ]));
    }

    [Test]
    public void Poster_InsertAlsoRenumbersReassignedNumberedPoster()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "old.jpg"), new(3, "f_C.jpg")]);

        var plan = Run(Posters, state,
            Req(Posters, @"D:\P\0002-old.jpg", "f_B"), Req(Posters, @"D:\Downloads\n.jpg", "f_N", 1));

        Assert.That(Moves(plan), Is.EqualTo(
        [
            ("n.jpg", "0001-f_N.jpg"),
            ("0001-f_A.jpg", "0002-f_A.jpg"),
            ("0002-old.jpg", "0003-f_B.jpg"),
            ("0003-f_C.jpg", "0004-f_C.jpg"),
        ]));
    }

    [TestCase(0)]
    [TestCase(9)]
    public void Poster_NumberOutOfRange_IsProblem(int number)
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_B.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\n.jpg", "f_N", number));

        Assert.That(plan.Items[0].Problem, Is.EqualTo("Number must be from 1 to 3."));
    }

    [Test]
    public void Poster_SameNumberTwice_FlagsBoth()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_B.jpg")]);

        var plan = Run(Posters, state,
            Req(Posters, @"D:\Downloads\x.jpg", "f_X", 2), Req(Posters, @"D:\Downloads\y.jpg", "f_Y", 2));

        Assert.That(plan.Items.Select(item => item.Problem),
            Is.EqualTo(["Number 2 is chosen twice.", "Number 2 is chosen twice."]));
    }

    [Test]
    public void Poster_InsertBlockedByUnnumberedPoster()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg")], ["random.jpg"]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\n.jpg", "f_N", 1));

        Assert.That(plan.Items[0].Problem, Does.Contain("no number"));
    }

    [Test]
    public void Poster_InsertAllowedWhenUnnumberedFileIsTheOneBeingAssigned()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg")], ["x.jpg"]);

        var plan = Run(Posters, state, Req(Posters, @"D:\P\x.jpg", "f_X", 1));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(Moves(plan), Is.EqualTo([("x.jpg", "0001-f_X.jpg"), ("0001-f_A.jpg", "0002-f_A.jpg")]));
        }
    }

    [Test]
    public void Poster_InsertBlockedByRepeatedNumbers()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(1, "f_B.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\n.jpg", "f_N", 1));

        Assert.That(plan.Items[0].Problem, Does.Contain("repeated"));
    }

    [Test]
    public void Poster_InsertBlockedBySharedId()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_A.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\n.jpg", "f_N", 1));

        Assert.That(plan.Items[0].Problem, Does.Contain("same id"));
    }

    [Test]
    public void Poster_NumberedFileCannotGetTypedNumber()
    {
        var state = PosterState(Known, [new(1, "x.jpg"), new(2, "old.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\P\0002-old.jpg", "f_A", 1));

        Assert.That(plan.Items[0].Problem, Is.EqualTo("This poster already has a number."));
    }

    [Test]
    public void Poster_NumberedFileFromAnotherFolder_GetsTheNextFreeNumber()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "f_B.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\Downloads\0002-whatever.jpg", "f_C"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(plan.Items[0].NewName, Is.EqualTo("0003-f_C.jpg"));
            Assert.That(plan.Items[0].PosterNumber, Is.EqualTo(3));
        }
    }

    [Test]
    public void Poster_NumberedFileInTheFolder_KeepsItsNumber()
    {
        var state = PosterState(Known, [new(1, "f_A.jpg"), new(2, "wrong.jpg")]);

        var plan = Run(Posters, state, Req(Posters, @"D:\P\0002-wrong.jpg", "f_B"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.IsValid, Is.True);
            Assert.That(plan.Items[0].NewName, Is.EqualTo("0002-f_B.jpg"));
            Assert.That(plan.Items[0].PosterNumber, Is.EqualTo(2));
        }
    }
}