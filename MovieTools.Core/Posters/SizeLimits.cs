using System.Globalization;

namespace MovieTools.Core.Posters;

public static class SizeLimits
{
    public const int Min = 1;
    public const int Max = 10000;

    public static bool IsValid(int side) => side is >= Min and <= Max;

    public static int Require(int side, string paramName) =>
        IsValid(side)
            ? side
            : throw new ArgumentOutOfRangeException(paramName, side, $"Size must be between {Min} and {Max} pixels.");

    public static int? Parse(string? text) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int side) && IsValid(side)
            ? side
            : null;
}