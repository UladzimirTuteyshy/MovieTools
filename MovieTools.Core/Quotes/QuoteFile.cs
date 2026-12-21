using System.Buffers;
using System.Text;

namespace MovieTools.Core.Quotes;

public static class QuoteFile
{
    private static readonly UTF8Encoding Utf8 = new(false);
    private static readonly SearchValues<char> SeparatorChars = SearchValues.Create("|-: \t");
    private static readonly SearchValues<char> BlankChars = SearchValues.Create("| \t");

    public static int Count(string path) => Rows(path).Count;

    public static List<string> Rows(string path)
    {
        var rows = new List<string>();
        bool inBody = false;

        foreach (string line in File.ReadLines(path, Utf8))
        {
            string row = line.Trim();
            if (row.Length == 0 || row[0] != '|') continue;

            if (!inBody) inBody = row.Contains('-') && row.AsSpan().IndexOfAnyExcept(SeparatorChars) < 0;
            else if (row.AsSpan().IndexOfAnyExcept(BlankChars) >= 0) rows.Add(row);
        }

        return rows;
    }

    private static bool IsSeparator(ReadOnlySpan<char> row) =>
        row.Contains('-') && row.IndexOfAnyExcept(SeparatorChars) < 0;

    private static bool HasText(ReadOnlySpan<char> row) => row.IndexOfAnyExcept(BlankChars) >= 0;
}