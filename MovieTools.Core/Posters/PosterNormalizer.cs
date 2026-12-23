namespace MovieTools.Core.Posters;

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