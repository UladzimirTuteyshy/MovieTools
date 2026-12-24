using MovieTools.Core.Movies;
using MovieTools.Tests.Support;

namespace MovieTools.Tests.Movies;

public class MovieRepositoryTests : TempDirTests
{
    private MovieRepository Repository => new(PathOf("movie_log.xlsx"));

    private static (string Sheet, string Table, string[] Headers, string[][] Rows) Films(params string[][] rows) =>
        ("Films", "Table_Films", MovieLogFile.Headers, rows);

    private static (string Sheet, string Table, string[] Headers, string[][] Rows) Series(params string[][] rows) =>
        ("Series", "Table_Series", MovieLogFile.Headers, rows);

    private void Save(params (string Sheet, string Table, string[] Headers, string[][] Rows)[] tables) =>
        MovieLogFile.Save(PathOf("movie_log.xlsx"), tables);

    [Test]
    public void GetEntries_ReadsFilmsAndSeries()
    {
        Save(Films(["f_A_2000", "A", "2000"], ["f_B_2001", "B", "2001"]),
             Series(["s_C_2010", "C", "2010"]));

        Assert.That(Repository.GetEntries(), Is.EqualTo(
        [
            new MovieEntry("f", "f_A_2000", "A", "2000"),
            new MovieEntry("f", "f_B_2001", "B", "2001"),
            new MovieEntry("s", "s_C_2010", "C", "2010"),
        ]));
    }

    [Test]
    public void GetEntries_TrimsValues()
    {
        Save(Films([" f_A_2000 ", " A ", " 2000 "]), Series(["s_C_2010", "C", "2010"]));

        Assert.That(Repository.GetEntries()[0], Is.EqualTo(new MovieEntry("f", "f_A_2000", "A", "2000")));
    }

    [Test]
    public void GetEntries_SkipsRowsWithoutId()
    {
        Save(Films(["f_A_2000", "A", "2000"], ["", "Ghost", "1999"]),
             Series(["s_C_2010", "C", "2010"]));

        Assert.That(Repository.GetEntries().Select(entry => entry.Id), Is.EqualTo(["f_A_2000", "s_C_2010"]));
    }

    [Test]
    public void GetEntries_IgnoresInvisibleVariationSelectorInHeaders()
    {
        string[] headers = ["🆔", "[Original]", "🗓\uFE0F"];
        Save(("Films", "Table_Films", headers, [["f_A_2000", "A", "2000"]]),
             Series(["s_C_2010", "C", "2010"]));

        Assert.That(Repository.GetEntries()[0].Year, Is.EqualTo("2000"));
    }

    [Test]
    public void GetEntries_MissingTable_ThrowsWithTableName()
    {
        Save(Films(["f_A_2000", "A", "2000"]));

        var ex = Assert.Throws<InvalidOperationException>(() => Repository.GetEntries());

        Assert.That(ex.Message, Does.Contain("Table_Series"));
    }

    [Test]
    public void GetEntries_MissingColumn_ThrowsWithColumnName()
    {
        string[] headers = ["🆔", "🗓"];
        Save(("Films", "Table_Films", headers, [["f_A_2000", "2000"]]),
             Series(["s_C_2010", "C", "2010"]));

        var ex = Assert.Throws<InvalidOperationException>(() => Repository.GetEntries());

        Assert.That(ex.Message, Does.Contain("[Original]"));
    }

    [Test]
    public void GetEntries_WorksWhileFileIsOpenElsewhere()
    {
        Save(Films(["f_A_2000", "A", "2000"]), Series(["s_C_2010", "C", "2010"]));
        using var other = new FileStream(PathOf("movie_log.xlsx"), FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);

        Assert.That(Repository.GetEntries(), Has.Count.EqualTo(2));
    }
}