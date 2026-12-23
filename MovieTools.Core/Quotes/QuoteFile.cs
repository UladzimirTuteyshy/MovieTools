using System.Buffers;

namespace MovieTools.Core.Quotes;

public static class QuoteFile
{
    private static readonly SearchValues<char> SeparatorChars = SearchValues.Create("|-: \t");
    private static readonly SearchValues<char> BlankChars = SearchValues.Create("| \t");

    public static List<string> Rows(string path)
    {
        var rows = new List<string>();
        bool inBody = false;

        foreach (string line in File.ReadLines(path))
        {
            string row = line.Trim();
            if (row.Length == 0 || row[0] != '|') continue;

            if (!inBody) inBody = IsSeparator(row);
            else if (HasText(row)) rows.Add(row);
        }

        return rows;
    }

    private static bool IsSeparator(ReadOnlySpan<char> row) =>
        row.Contains('-') && row.IndexOfAnyExcept(SeparatorChars) < 0;

    private static bool HasText(ReadOnlySpan<char> row) => row.IndexOfAnyExcept(BlankChars) >= 0;
}