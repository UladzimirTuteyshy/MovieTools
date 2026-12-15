using System.Buffers;
using System.Text;

namespace MovieTools.Core.Quotes;

public static class QuoteFile
{
    private static readonly UTF8Encoding Utf8 = new(false);
    private static readonly SearchValues<char> SeparatorChars = SearchValues.Create("|-: \t");
    private static readonly SearchValues<char> BlankChars = SearchValues.Create("| \t");

    /// <summary>
    /// Counts the quotes of a quote file: the table rows below the header where at least one cell has text.
    /// A row is one quote, whether it holds a localized text and an original or only one of them.
    /// </summary>
    public static int Count(string path)
    {
        bool inBody = false;
        int count = 0;

        foreach (string line in File.ReadLines(path, Utf8))
        {
            var row = line.AsSpan().Trim();
            if (row.IsEmpty || row[0] != '|') continue;

            if (!inBody)
                inBody = IsSeparator(row);
            else if (HasText(row))
                count++;
        }

        return count;
    }

    private static bool IsSeparator(ReadOnlySpan<char> row) =>
        row.Contains('-') && row.IndexOfAnyExcept(SeparatorChars) < 0;

    private static bool HasText(ReadOnlySpan<char> row) => row.IndexOfAnyExcept(BlankChars) >= 0;
}