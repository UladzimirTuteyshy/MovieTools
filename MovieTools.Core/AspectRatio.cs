using System.Diagnostics.CodeAnalysis;

namespace MovieTools.Core;

public record AspectRatio(int Width, int Height)
{
    public static readonly IReadOnlyList<string> Presets = ["2:3", "3:4", "1:1", "4:5", "16:9"];

    public static bool TryParse(string? text, [NotNullWhen(true)] out AspectRatio? ratio)
    {
        ratio = null;
        var parts = text?.Split(':');
        if (parts is not { Length: 2 }) return false;

        if (!int.TryParse(parts[0], out int w) || !int.TryParse(parts[1], out int h)) return false;
        if (w < 1 || h < 1) return false;

        ratio = new AspectRatio(w, h);
        return true;
    }

    public int HeightFor(int width) =>
        (int)Math.Round(width * (double)Height / Width, MidpointRounding.AwayFromZero);

    public int WidthFor(int height) =>
        (int)Math.Round(height * (double)Width / Height, MidpointRounding.AwayFromZero);
}