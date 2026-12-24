using ClosedXML.Excel;

namespace MovieTools.Tests.Support;

internal static class MovieLogFile
{
    public static readonly string[] Headers = ["🆔", "[Original]", "🗓"];

    public static void Create(string path, params (string Id, string Original, string Year)[] films) =>
        Save(path,
            ("Films", "Table_Films", Headers, [.. films.Select(string[] (film) => [film.Id, film.Original, film.Year])]),
            ("Series", "Table_Series", Headers, [["s_Series_2000", "Series", "2000"]]));

    public static void Save(string path, params (string Sheet, string Table, string[] Headers, string[][] Rows)[] tables)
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

        workbook.SaveAs(path);
    }
}