namespace MovieTools.Core;

/// <summary>Что нужно исправить в папке: размеры и нумерация.</summary>
public record NormalizeStatus(SizeScan Size, List<FileRename> Renames)
{
    public int ToResize => Size.Mismatched.Count;
    public int ToRenumber => Renames.Count;
    public int Unreadable => Size.Unreadable.Count;
    public bool NeedsFix => ToResize > 0 || ToRenumber > 0;
}

public record NormalizeResult(List<string> ResizedLines, RenameBatch Renames);

public class PosterNormalizer(string folder)
{
    private readonly string _folder = folder;

    public NormalizeStatus Inspect(PosterSize target) =>
        new(new PosterResizer(_folder).Scan(target), new PosterFolder(_folder).PlanNormalize());

    /// <summary>Сначала ресайз, затем нумерация. Состояние папки читается заново.</summary>
    public NormalizeResult Run(PosterSize target)
    {
        var resizer = new PosterResizer(_folder);
        var scan = resizer.Scan(target);
        resizer.Resize(scan.Mismatched, target);
        var lines = scan.Mismatched.Select(c => c.Describe(target)).ToList();

        var posters = new PosterFolder(_folder);
        var batch = posters.Apply(posters.PlanNormalize());

        return new NormalizeResult(lines, batch);
    }
}