using ClosedXML.Excel;

namespace MovieTools.Core.Movies;

public record MovieEntry(string Kind, string Id, string Original, string Year);

public class MovieRepository(string xlsxPath)
{
    private const string FilmsTable = "Table_Films";
    private const string SeriesTable = "Table_Series";

    public List<MovieEntry> GetEntries()
    {
        using var stream = new FileStream(xlsxPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var workbook = new XLWorkbook(stream);

        return [.. ReadTable(workbook, FilmsTable, "f"), .. ReadTable(workbook, SeriesTable, "s")];
    }

    public List<string> GetAllIds() => [.. GetEntries().Select(e => e.Id)];

    private static List<MovieEntry> ReadTable(XLWorkbook workbook, string tableName, string kind)
    {
        var table = workbook.Worksheets
            .SelectMany(sheet => sheet.Tables)
            .FirstOrDefault(t => t.Name == tableName)
            ?? throw new InvalidOperationException($"The workbook has no table {tableName}.");

        int idColumn = FindColumn(table, "🆔");
        int originalColumn = FindColumn(table, "[Original]");
        int yearColumn = FindColumn(table, "🗓");

        return [.. table.DataRange.Rows()
            .Select(row => new MovieEntry(
                kind,
                row.Cell(idColumn).GetString().Trim(),
                row.Cell(originalColumn).GetString().Trim(),
                row.Cell(yearColumn).GetString().Trim()))
            .Where(entry => entry.Id.Length > 0)];
    }

    private static int FindColumn(IXLTable table, string header)
    {
        static string Clean(string text) => text.Replace("\uFE0F", "").Trim();

        var field = table.Fields.FirstOrDefault(f => Clean(f.Name) == Clean(header))
            ?? throw new InvalidOperationException($"Table {table.Name} has no column \"{header}\".");

        return field.Index + 1;
    }
}