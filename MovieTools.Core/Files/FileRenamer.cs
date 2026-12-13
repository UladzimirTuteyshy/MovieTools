namespace MovieTools.Core.Files;

public record FileRename(string OldName, string NewName);

public class FileRenamer(string folder)
{
    public List<FileRename> Apply(IReadOnlyList<FileRename> renames)
    {
        FileMover.Apply([.. renames.Select(rename => new FileMove(PathOf(rename.OldName), PathOf(rename.NewName)))]);
        return [.. renames];
    }

    private string PathOf(string name) => Path.Combine(folder, name);
}