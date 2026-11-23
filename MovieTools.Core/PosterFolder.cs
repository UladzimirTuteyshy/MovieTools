namespace MovieTools.Core;

public class PosterFolder(string folder)
{
    public PosterScan Scan()
    {
        var files = new List<PosterFile>();
        var unnumbered = new List<string>();

        foreach (var name in PosterDirectory.EnumerateJpgNames(folder))
        {
            if (PosterFile.TryParse(name, out var file)) files.Add(file);
            else unnumbered.Add(name);
        }

        return new PosterScan(
            [.. files.OrderBy(f => f.Number).ThenBy(f => f.FileName, StringComparer.Ordinal)],
            [.. unnumbered.Order(StringComparer.Ordinal)],
            [.. files.GroupBy(f => f.Number).Where(g => g.Count() > 1).Select(g => g.Key).Order()]);
    }

    public List<FileRename> Reorder(IEnumerable<PosterPlacement> placements)
    {
        var scan = Scan();
        if (!scan.CanEdit)
            throw new InvalidOperationException(
                "The folder has files without a number or with repeated numbers. Renumber them first.");

        return Apply(PlacementReorderer.Plan(scan.Files, placements));
    }

    public List<FileRename> PlanNormalize()
    {
        var scan = Scan();

        var entries = scan.Files
            .Select(f => (OldName: f.FileName, f.Tail))
            .Concat(scan.Unnumbered.Select(name => (OldName: name, Tail: name)));

        var renames = new List<FileRename>();
        int number = 0;
        foreach (var (oldName, tail) in entries)
        {
            var newName = new PosterFile(++number, tail).FileName;
            if (newName != oldName) renames.Add(new FileRename(oldName, newName));
        }
        return renames;
    }

    public List<FileRename> Apply(IReadOnlyList<FileRename> renames)
    {
        EnsureTargetsAreFree(renames);

        var done = new List<FileRename>();
        try
        {
            foreach (var rename in renames)
            {
                Move(rename.OldName, rename.NewName);
                done.Add(rename);
            }
        }
        catch
        {
            Rollback(done);
            throw;
        }

        return done;
    }

    // A target may be a name vacated by an earlier rename in the same list, so the order of renames matters.
    private void EnsureTargetsAreFree(IReadOnlyList<FileRename> renames)
    {
        var vacated = renames.Select(r => r.OldName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var occupied = renames.FirstOrDefault(r => !vacated.Contains(r.NewName) && File.Exists(PathOf(r.NewName)));

        if (occupied is not null)
            throw new IOException($"File {occupied.NewName} already exists. Nothing was changed.");
    }

    private void Rollback(List<FileRename> done)
    {
        foreach (var rename in Enumerable.Reverse(done))
            Move(rename.NewName, rename.OldName);
    }

    private void Move(string from, string to) => File.Move(PathOf(from), PathOf(to));

    private string PathOf(string name) => Path.Combine(folder, name);
}