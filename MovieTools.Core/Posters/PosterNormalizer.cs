namespace MovieTools.Core.Posters;

public class PosterNormalizer(string folder, PosterSizeCache? cache = null)
{
    public NormalizeStatus Inspect(PosterSize target) =>
        new(new PosterResizer(folder, cache).Scan(target), new PosterFolder(folder).PlanNormalize());

    public NormalizeResult Run(PosterSize target)
    {
        var resizer = new PosterResizer(folder, cache);
        var scan = resizer.Scan(target);
        resizer.Resize(scan.Mismatched, target);

        var posters = new PosterFolder(folder);
        var renames = posters.Apply(posters.PlanNormalize());

        return new NormalizeResult([.. scan.Mismatched.Select(c => c.Describe(target))], renames);
    }
}