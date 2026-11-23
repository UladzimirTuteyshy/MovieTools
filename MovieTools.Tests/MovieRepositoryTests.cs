using ClosedXML.Excel;
using MovieTools.Core;
using NUnit.Framework;

namespace MovieTools.Tests;

public class MovieRepositoryTests : TempDirTests
{
    private static readonly string[] DefaultHeaders = ["🆔", "[Original]", "🗓"];

    private MovieRepository Repository => new(PathOf("movie_log.xlsx"));

    private static (string Sheet, string Table, string[] Headers, string[][] Rows) Films(params string[][] rows) =>
        ("Films", "Table_Films", DefaultHeaders, rows);

    private static (string Sheet, string Table, string[] Headers, string[][] Rows) Series(params string[][] rows) =>
        ("Series", "Table_Series", DefaultHeaders, rows);

    private void Save(params (string Sheet, string Table, string[] Headers, string[][] Rows)[] tables)
    {
        using var workbook = new XLWorkbook();
        foreach (var (sheetName, tableName, headers, rows) in tables)
        {
            var sheet = workbook.AddWorksheet(sheetName);
            for (int column = 0; column < headers.Length; column++)
                sheet.Cell(1, column + 1).Value = headers[column];

            for (int row = 0; row < rows.Length; row++)
                for (int column = 0; column < rows[row].Length; column++)
                    sheet.Cell(row + 2, column + 1).Value = rows[row][column];

            sheet.Range(1, 1, rows.Length + 1, headers.Length).CreateTable(tableName);
        }

        workbook.SaveAs(PathOf("movie_log.xlsx"));
    }

    [Test]
    public void GetEntries_ReadsFilmsAndSeries()
    {
        Save(Films(new[] { "f_A_2000", "A", "2000" }, new[] { "f_B_2001", "B", "2001" }),
             Series(new[] { "s_C_2010", "C", "2010" }));

        Assert.That(Repository.GetEntries(), Is.EqualTo(new[]
        {
            new MovieEntry("f", "f_A_2000", "A", "2000"),
            new MovieEntry("f", "f_B_2001", "B", "2001"),
            new MovieEntry("s", "s_C_2010", "C", "2010"),
        }));
    }

    [Test]
    public void GetEntries_TrimsValues()
    {
        Save(Films(new[] { " f_A_2000 ", " A ", " 2000 " }), Series(new[] { "s_C_2010", "C", "2010" }));

        Assert.That(Repository.GetEntries()[0], Is.EqualTo(new MovieEntry("f", "f_A_2000", "A", "2000")));
    }

    [Test]
    public void GetEntries_SkipsRowsWithoutId()
    {
        Save(Films(new[] { "f_A_2000", "A", "2000" }, new[] { "", "Ghost", "1999" }),
             Series(new[] { "s_C_2010", "C", "2010" }));

        Assert.That(Repository.GetAllIds(), Is.EqualTo(["f_A_2000", "s_C_2010"]));
    }

    [Test]
    public void GetEntries_IgnoresInvisibleVariationSelectorInHeaders()
    {
        string[] headers = ["🆔", "[Original]", "🗓\uFE0F"];
        Save(("Films", "Table_Films", headers, [["f_A_2000", "A", "2000"]]),
             Series(new[] { "s_C_2010", "C", "2010" }));

        Assert.That(Repository.GetEntries()[0].Year, Is.EqualTo("2000"));
    }

    [Test]
    public void GetEntries_MissingTable_ThrowsWithTableName()
    {
        Save(Films(new[] { "f_A_2000", "A", "2000" }));

        var ex = Assert.Throws<InvalidOperationException>(() => Repository.GetEntries());

        Assert.That(ex.Message, Does.Contain("Table_Series"));
    }

    [Test]
    public void GetEntries_MissingColumn_ThrowsWithColumnName()
    {
        string[] headers = ["🆔", "🗓"];
        Save(("Films", "Table_Films", headers, [["f_A_2000", "2000"]]),
             Series(new[] { "s_C_2010", "C", "2010" }));

        var ex = Assert.Throws<InvalidOperationException>(() => Repository.GetEntries());

        Assert.That(ex.Message, Does.Contain("[Original]"));
    }

    [Test]
    public void GetEntries_WorksWhileFileIsOpenElsewhere()
    {
        Save(Films(new[] { "f_A_2000", "A", "2000" }), Series(new[] { "s_C_2010", "C", "2010" }));
        using var other = new FileStream(PathOf("movie_log.xlsx"), FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);

        Assert.That(Repository.GetEntries(), Has.Count.EqualTo(2));
    }
}