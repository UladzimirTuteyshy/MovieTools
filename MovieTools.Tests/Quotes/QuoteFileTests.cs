using MovieTools.Core.Collections;
using MovieTools.Core.Quotes;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Quotes;

public class QuoteFileTests : TempDirTests
{
    private string Write(params ReadOnlySpan<string> lines)
    {
        string path = PathOf("f_A_2000.md");
        File.WriteAllText(path, string.Join(Environment.NewLine, lines.ToArray()));
        return path;
    }

    [Test]
    public void Rows_NewTemplate_IsZero()
    {
        string path = PathOf("f_A_2000.md");
        File.WriteAllText(path, FileTemplates.Quote);

        Assert.That(QuoteFile.Rows(path), Is.Empty);
    }

    [Test]
    public void Rows_CountsEveryRowWithTextInAnyColumn()
    {
        string path = Write(
            "", "|**Localized**|**Original**|", "|-|-|",
            "|Привет|Hello|", "|Только перевод||", "||Only original|", "| | |");

        Assert.That(QuoteFile.Rows(path), Has.Count.EqualTo(3));
    }

    [Test]
    public void Rows_AcceptsSeparatorsWithSpacesAndColons()
    {
        string path = Write("| A | B |", "| --- | :-: |", "|one|two|");

        Assert.That(QuoteFile.Rows(path), Has.Count.EqualTo(1));
    }

    [Test]
    public void Rows_MultilineCellsWithBreakTags_AreOneQuote()
    {
        string path = Write("|A|B|", "|-|-|", "|— Волнуетесь?<br />— Да.|— Nervous?<br />— Yes.|");

        Assert.That(QuoteFile.Rows(path), Has.Count.EqualTo(1));
    }

    [Test]
    public void Rows_IgnoresTextOutsideTheTable()
    {
        string path = Write("# Title", "some text", "|A|B|", "|-|-|", "|one|two|", "", "footer text");

        Assert.That(QuoteFile.Rows(path), Has.Count.EqualTo(1));
    }

    [Test]
    public void Rows_FileWithoutTable_IsZero()
    {
        string path = Write("just text", "more text");

        Assert.That(QuoteFile.Rows(path), Is.Empty);
    }
}