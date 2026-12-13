using ClosedXML.Excel;

namespace MovieTools.Tests.Support;

internal static class MovieLogFile
{
    public static void Create(string path, params (string Id, string Original, string Year)[] films)
    {
        using var workbook = new XLWorkbook();
        AddTable(workbook, "Films", "Table_Films", films);
        AddTable(workbook, "Series", "Table_Series", [("s_Series_2000", "Series", "2000")]);
        workbook.SaveAs(path);
    }

    private static void AddTable(
        XLWorkbook workbook, string sheetName, string tableName, (string Id, string Original, string Year)[] rows)
    {
        var sheet = workbook.AddWorksheet(sheetName);
        string[] headers = ["🆔", "[Original]", "🗓"];
        for (int column = 0; column < headers.Length; column++)
            sheet.Cell(1, column + 1).Value = headers[column];

        for (int row = 0; row < rows.Length; row++)
        {
            sheet.Cell(row + 2, 1).Value = rows[row].Id;
            sheet.Cell(row + 2, 2).Value = rows[row].Original;
            sheet.Cell(row + 2, 3).Value = rows[row].Year;
        }

        sheet.Range(1, 1, rows.Length + 1, headers.Length).CreateTable(tableName);
    }
}