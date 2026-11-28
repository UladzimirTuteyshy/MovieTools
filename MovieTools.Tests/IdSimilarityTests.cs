using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class IdSimilarityTests
{
    private static int? Distance(string first, string second) =>
        IdSimilarity.Distance(IdSimilarity.Key(first), IdSimilarity.Key(second));

    [TestCase("f_Don't_Stop-2001", "fdontstop2001")]
    [TestCase("F_ALIEN_1979", "falien1979")]
    [TestCase("f_Ёлки_2010", "fелки2010")]
    [TestCase("f_Amélie_2001", "famelie2001")]
    [TestCase("f_Tom_&_Jerry_1992", "ftomjerry1992")]
    public void Key_IgnoresCaseMarksAndPunctuation(string id, string expected) =>
        Assert.That(IdSimilarity.Key(id), Is.EqualTo(expected));

    [TestCase("f_Елки_2010", "f_Ёлки_2010", 0)]
    [TestCase("f_Don't_Stop_2001", "f_Dont_Stop_2001", 0)]
    [TestCase("f_Gladiator_2000", "f_Gladiater_2000", 1)]
    [TestCase("f_Tom_and_Jerry_1992", "f_Tom_&_Jerry_1992", 3)]
    [TestCase("Casablanca", "Casablanka", 1)]
    public void Distance_NearNames_ReturnsNumberOfDifferences(string first, string second, int expected) =>
        Assert.That(Distance(first, second), Is.EqualTo(expected));

    [TestCase("f_Deadpool_2016", "f_Deadpool_2_2018")]
    [TestCase("f_X_2010", "s_X_2010")]
    [TestCase("f_Alpha_2000", "f_Omega_2000")]
    [TestCase("f_Up_2009", "f_Ox_2009")]
    [TestCase("f_A_2000", "f_Abcdefg_2000")]
    [TestCase("f_The_Matrix_1999", "f_Matrix_The_1999")]
    public void Distance_DifferentNames_ReturnsNull(string first, string second) =>
        Assert.That(Distance(first, second), Is.Null);

    [Test]
    public void Distance_EmptyKey_ReturnsNull() =>
        Assert.That(IdSimilarity.Distance("", "fa2000"), Is.Null);
}