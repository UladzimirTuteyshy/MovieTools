using MovieTools.Core.Collections;
using MovieTools.Core.IdFix;

namespace MovieTools.Tests.IdFix;

public class IdFixPlannerTests
{
    private static IdFixPlan Plan(string[] files, CollectionNaming naming, params string[] ids) =>
        IdFixPlanner.Plan(files, naming, ids);

    [Test]
    public void YoInsteadOfYe_IsFixedWithExactIdFromExcel()
    {
        var plan = Plan(["f_Елки_2010.md"], CollectionNaming.Quotes, "f_Ёлки_2010");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.EqualTo([new IdFixMatch("f_Елки_2010.md", "f_Ёлки_2010.md", 0)]));
            Assert.That(plan.Unresolved, Is.Empty);
        }
    }

    [Test]
    public void ApostropheRule_IsFixed()
    {
        var plan = Plan(["f_Don't_Stop_2001.md"], CollectionNaming.Quotes, "f_Dont_Stop_2001");

        Assert.That(plan.Confident, Is.EqualTo([new IdFixMatch("f_Don't_Stop_2001.md", "f_Dont_Stop_2001.md", 0)]));
    }

    [Test]
    public void SmallDifference_IsFixedAndReportsDistance()
    {
        var plan = Plan(["f_Gladiater_2000.md"], CollectionNaming.Quotes, "f_Gladiator_2000");

        Assert.That(plan.Confident, Is.EqualTo([new IdFixMatch("f_Gladiater_2000.md", "f_Gladiator_2000.md", 1)]));
    }

    [Test]
    public void AndInsteadOfAmpersand_IsFixed()
    {
        var plan = Plan(["f_Tom_&_Jerry_1992.md"], CollectionNaming.Quotes, "f_Tom_and_Jerry_1992");

        Assert.That(plan.Confident, Is.EqualTo([new IdFixMatch("f_Tom_&_Jerry_1992.md", "f_Tom_and_Jerry_1992.md", 3)]));
    }

    [Test]
    public void Posters_KeepNumberPrefix()
    {
        var plan = Plan(["0007-f_Елки_2010.jpg"], CollectionNaming.Posters, "f_Ёлки_2010");

        Assert.That(plan.Confident, Is.EqualTo([new IdFixMatch("0007-f_Елки_2010.jpg", "0007-f_Ёлки_2010.jpg", 0)]));
    }

    [Test]
    public void UnnumberedPoster_StaysUnnumbered()
    {
        var plan = Plan(["f_Елки_2010.jpg"], CollectionNaming.Posters, "f_Ёлки_2010");

        Assert.That(plan.Confident, Is.EqualTo([new IdFixMatch("f_Елки_2010.jpg", "f_Ёлки_2010.jpg", 0)]));
    }

    [Test]
    public void ExtensionCase_IsPreserved()
    {
        var plan = Plan(["f_Елки_2010.MD"], CollectionNaming.Quotes, "f_Ёлки_2010");

        Assert.That(plan.Confident, Is.EqualTo([new IdFixMatch("f_Елки_2010.MD", "f_Ёлки_2010.MD", 0)]));
    }

    [TestCase("f_A_2000.md", "f_A_2000")]
    [TestCase("F_A_2000.md", "f_a_2000")]
    public void LinkedFiles_NeedNoFix(string file, string id)
    {
        var plan = Plan([file], CollectionNaming.Quotes, id);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved, Is.Empty);
        }
    }

    [Test]
    public void OtherExtensions_AreIgnored()
    {
        var plan = Plan(["notes.txt"], CollectionNaming.Quotes, "f_A_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved, Is.Empty);
        }
    }

    [Test]
    public void SequelWithDifferentYear_IsNotMatched()
    {
        var plan = Plan(["f_Deadpool_2_2018.md"], CollectionNaming.Quotes, "f_Deadpool_2016");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved.Select(c => c.OldName), Is.EqualTo(["f_Deadpool_2_2018.md"]));
            Assert.That(plan.Unresolved[0].NewNames, Is.Empty);
        }
    }

    [Test]
    public void IdThatAlreadyHasAFile_IsNotOffered()
    {
        var plan = Plan(["f_Gladiator_2000.md", "f_Gladiater_2000.md"], CollectionNaming.Quotes, "f_Gladiator_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved.Select(c => c.OldName), Is.EqualTo(["f_Gladiater_2000.md"]));
            Assert.That(plan.Unresolved[0].NewNames, Is.Empty);
        }
    }

    [Test]
    public void EquallyCloseCandidates_AreUnresolved()
    {
        var plan = Plan(["f_Abcf_2000.md"], CollectionNaming.Quotes, "f_Abcd_2000", "f_Abce_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved, Has.Count.EqualTo(1));
            Assert.That(plan.Unresolved[0].NewNames, Is.EquivalentTo(["f_Abcd_2000.md", "f_Abce_2000.md"]));
        }
    }

    [Test]
    public void TwoFilesClaimingOneId_ClosestWins()
    {
        var plan = Plan(["f_Gladiater_2000.md", "f_Gladiaxer_2000.md"], CollectionNaming.Quotes, "f_Gladiator_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident,
                Is.EqualTo([new IdFixMatch("f_Gladiater_2000.md", "f_Gladiator_2000.md", 1)]));
            Assert.That(plan.Unresolved.Select(c => c.OldName), Is.EqualTo(["f_Gladiaxer_2000.md"]));
        }
    }

    [Test]
    public void TwoFilesEquallyClose_AreBothUnresolved()
    {
        var plan = Plan(["f_Елки_2010.md", "f-Елки-2010.md"], CollectionNaming.Quotes, "f_Ёлки_2010");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved.Select(c => c.OldName), Is.EqualTo(["f-Елки-2010.md", "f_Елки_2010.md"]));
        }
    }

    [Test]
    public void DuplicatePosters_AreBothUnresolvedWithOwnNumbers()
    {
        var plan = Plan(["0002-f_Елки_2010.jpg", "0001-f_Елки_2010.jpg"], CollectionNaming.Posters, "f_Ёлки_2010");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved.Select(c => c.OldName),
                Is.EqualTo(["0001-f_Елки_2010.jpg", "0002-f_Елки_2010.jpg"]));
            Assert.That(plan.Unresolved[0].NewNames, Is.EqualTo(["0001-f_Ёлки_2010.jpg"]));
            Assert.That(plan.Unresolved[1].NewNames, Is.EqualTo(["0002-f_Ёлки_2010.jpg"]));
        }
    }

    [Test]
    public void NoMatch_IsUnresolvedWithoutCandidates()
    {
        var plan = Plan(["cover.md"], CollectionNaming.Quotes, "f_A_2000");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(plan.Confident, Is.Empty);
            Assert.That(plan.Unresolved, Has.Count.EqualTo(1));
            Assert.That(plan.Unresolved[0].NewNames, Is.Empty);
        }
    }

    [Test]
    public void Confident_AreSortedByOldName()
    {
        var plan = Plan(["f_Елки_2010.md", "f_Еж_2000.md"], CollectionNaming.Quotes, "f_Ёлки_2010", "f_Ёж_2000");

        Assert.That(plan.Confident.Select(match => match.OldName), Is.EqualTo(["f_Еж_2000.md", "f_Елки_2010.md"]));
    }
}