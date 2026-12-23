namespace MovieTools.Core.Files;

/// <summary>Writes a file through a temporary one, so a failure never leaves it half written.</summary>
public static class AtomicFile
{
    /// <summary>Creates the file or overwrites it.</summary>
    public static void Write(string path, string text) =>
        Write(path, temp => File.WriteAllText(temp, text));

    /// <summary>Creates the file or overwrites it with whatever <paramref name="save"/> writes.</summary>
    public static void Write(string path, Action<string> save) =>
        ThroughTemp(path, save, temp => File.Move(temp, path, overwrite: true));

    /// <summary>Creates a new file and fails when it already exists.</summary>
    public static void Create(string path, Action<string> save) =>
        ThroughTemp(path, save, temp => File.Move(temp, path));

    /// <summary>Overwrites a file that must already exist and keeps its attributes.</summary>
    public static void Replace(string path, string text) =>
        ThroughTemp(path, temp => File.WriteAllText(temp, text), temp => File.Replace(temp, path, null));

    private static void ThroughTemp(string path, Action<string> save, Action<string> commit)
    {
        string temp = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            save(temp);
            commit(temp);
        }
        catch
        {
            Rollback.Run([temp], File.Delete);
            throw;
        }
    }
}