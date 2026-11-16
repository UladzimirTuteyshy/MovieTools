using ClosedXML.Excel;

namespace MovieTools.Core;

public record MovieEntry(string Kind, string Id, string Original, string Year);

public class MovieRepository(string xlsxPath)
{
    private readonly string _xlsxPath = xlsxPath;

    public List<MovieEntry> GetEntries()
    {
        using var stream = new FileStream(
            _xlsxPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var wb = new XLWorkbook(stream);

        return [.. ReadTable(wb, "Table_Films", "f"),
                .. ReadTable(wb, "Table_Series", "s")];
    }

    public List<string> GetAllIds() => [.. GetEntries().Select(e => e.Id)];

    private static List<MovieEntry> ReadTable(XLWorkbook wb, string tableName, string kind)
    {
        var table = wb.Worksheets
            .SelectMany(ws => ws.Tables)
            .First(t => t.Name == tableName);

        int idCol = FindColumn(table, "🆔");
        int originalCol = FindColumn(table, "[Original]");
        int yearCol = FindColumn(table, "🗓");

        return [.. table.DataRange.Rows()
            .Select(r => new MovieEntry(
                kind,
                r.Cell(idCol).GetString().Trim(),
                r.Cell(originalCol).GetString().Trim(),
                r.Cell(yearCol).GetString().Trim()))
            .Where(e => e.Id.Length > 0)];
    }

    // Сравнение без невидимого символа U+FE0F, который Excel добавляет к некоторым эмодзи
    private static int FindColumn(IXLTable table, string header)
    {
        static string Clean(string s) => s.Replace("\uFE0F", "").Trim();

        var field = table.Fields.FirstOrDefault(f => Clean(f.Name) == Clean(header))
            ?? throw new InvalidOperationException(
                $"В таблице {table.Name} нет столбца «{header}»");

        return field.Index + 1;
    }
}