namespace MovieTools.Core;

public class FileRenamer(string folder)
{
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