using System.Diagnostics.CodeAnalysis;

namespace MovieTools.Core.Posters;

public record AspectRatio(int Width, int Height)
{
    public static readonly IReadOnlyList<string> Presets = ["2:3", "3:4", "1:1", "4:5", "16:9"];

    public static bool TryParse(string? text, [NotNullWhen(true)] out AspectRatio? ratio)
    {
        ratio = null;
        var parts = text?.Split(':');
        if (parts is not { Length: 2 }) return false;

        if (!int.TryParse(parts[0], out int width) || !int.TryParse(parts[1], out int height)) return false;
        if (width < 1 || height < 1) return false;

        ratio = new AspectRatio(width, height);
        return true;
    }

    public int HeightFor(int width) =>
        (int)Math.Round(width * (double)Height / Width, MidpointRounding.AwayFromZero);

    public int WidthFor(int height) =>
        (int)Math.Round(height * (double)Width / Height, MidpointRounding.AwayFromZero);

    public int? Counterpart(int side, bool sideIsWidth)
    {
        int other = sideIsWidth ? HeightFor(side) : WidthFor(side);
        return SizeLimits.IsValid(other) ? other : null;
    }
}