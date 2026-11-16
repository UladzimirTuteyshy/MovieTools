namespace MovieTools.Core;

public static class SizeLimits
{
    public const int Min = 1;
    public const int Max = 10000;

    public static bool IsValid(int side) => side is >= Min and <= Max;
}