using MovieTools.Core.Files;

namespace MovieTools.Core.Posters;

public record NormalizeStatus(SizeScan Size, List<FileRename> Renames)
{
    public int ToConvert { get; init; }
    public int NameTaken { get; init; }
    public int UnreadableToConvert { get; init; }

    public int ToResize => Size.Mismatched.Count;
    public int ToRenumber => Renames.Count;
    public int Unreadable => Size.Unreadable.Count + UnreadableToConvert;
    public bool NeedsFix => ToResize > 0 || ToRenumber > 0 || ToConvert > 0;
    public bool HasSizeProblem => NameTaken > 0 || Unreadable > 0;

    public string DescribeSizes()
    {
        var parts = new List<string>();
        if (ToConvert > 0) parts.Add($"To convert: {ToConvert}");
        if (NameTaken > 0) parts.Add($"Name taken: {NameTaken}");
        if (ToResize > 0) parts.Add($"To resize: {ToResize}");
        if (Unreadable > 0) parts.Add($"Unreadable: {Unreadable}");
        return string.Join(" · ", parts);
    }

    public string DescribeNumbering() => ToRenumber > 0 ? $"To renumber: {ToRenumber}" : "";
}

public record NormalizeResult(List<string> ResizedLines, List<FileRename> Renames)
{
    public int Converted { get; init; }

    public string Describe()
    {
        var parts = new List<string>();
        if (Converted > 0) parts.Add($"{Converted} converted");
        if (ResizedLines.Count > 0) parts.Add($"{ResizedLines.Count} resized");
        if (Renames.Count > 0) parts.Add($"{Renames.Count} renamed");
        return parts.Count == 0 ? "Nothing to fix" : string.Join(", ", parts);
    }
}

public class PosterNormalizer(string folder, PosterSizeCache? cache = null)
{
    public NormalizeStatus Inspect(PosterSize target)
    {
        var convert = new PosterConverter(folder).Scan();

        return new NormalizeStatus(new PosterResizer(folder, cache).Scan(target), new PosterFolder(folder).PlanNormalize())
        {
            ToConvert = convert.Files.Count,
            NameTaken = convert.NameTaken.Count,
            UnreadableToConvert = convert.Unreadable.Count
        };
    }

    public NormalizeResult Run(PosterSize target)
    {
        var converter = new PosterConverter(folder);
        int converted = converter.Run(converter.Scan());

        var resizer = new PosterResizer(folder, cache);
        var scan = resizer.Scan(target);
        resizer.Resize(scan.Mismatched, target);

        var posters = new PosterFolder(folder);
        var renames = posters.Apply(posters.PlanNormalize());

        return new NormalizeResult([.. scan.Mismatched.Select(c => c.Describe(target))], renames)
        {
            Converted = converted
        };
    }
}