using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace MovieTools.Core.Posters;

public record PosterFile(int Number, string Tail)
{
    private const int NumberLength = 4;
    private const char Separator = '-';

    public string FileName => Number.ToString().PadLeft(NumberLength, '0') + Separator + Tail;

    public static bool TryParse(string fileName, [NotNullWhen(true)] out PosterFile? file)
    {
        file = null;
        if (fileName.Length <= NumberLength + 1 || fileName[NumberLength] != Separator) return false;

        var digits = fileName.AsSpan(0, NumberLength);
        if (!int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out int number) || number < 1)
            return false;

        file = new PosterFile(number, fileName[(NumberLength + 1)..]);
        return true;
    }
}