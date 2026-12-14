using MovieTools.Core.Files;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace MovieTools.Core.Posters;

public enum Placement { Before, After }

public record PosterPlacement(int Poster, Placement Place, int Anchor);

public record PosterScan(List<PosterFile> Files, List<string> Unnumbered, List<int> DuplicateNumbers)
{
    public bool CanEdit => Unnumbered.Count == 0 && DuplicateNumbers.Count == 0;
    public int Count => Files.Count + Unnumbered.Count;
}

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

public record PosterSize(int Width, int Height)
{
    public int Width { get; } = SizeLimits.Require(Width, nameof(Width));
    public int Height { get; } = SizeLimits.Require(Height, nameof(Height));
}

public record ResizeCandidate(string FileName, int Width, int Height)
{
    public string Describe(PosterSize target) =>
        $"{FileName}: {Width}×{Height} → {target.Width}×{target.Height}";
}

public record SizeScan(List<ResizeCandidate> Mismatched, List<string> Unreadable);

public record NormalizeStatus(SizeScan Size, List<FileRename> Renames)
{
    public int ToConvert { get; init; }
    public int NameTaken { get; init; }
    public int UnreadableToConvert { get; init; }

    public int ToResize => Size.Mismatched.Count;
    public int ToRenumber => Renames.Count;
    public int Unreadable => Size.Unreadable.Count + UnreadableToConvert;
    public bool NeedsFix => ToResize > 0 || ToRenumber > 0 || ToConvert > 0;
}

public record NormalizeResult(List<string> ResizedLines, List<FileRename> Renames)
{
    public int Converted { get; init; }
}