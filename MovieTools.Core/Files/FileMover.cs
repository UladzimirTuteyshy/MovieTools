namespace MovieTools.Core.Files;

public record FileMove(string From, string To);

public static class FileMover
{
    public static List<FileMove> Apply(IReadOnlyList<FileMove> moves)
    {
        EnsureTargetsAreFree(moves);

        var done = new List<FileMove>();
        try
        {
            foreach (var move in moves)
            {
                File.Move(move.From, move.To);
                done.Add(move);
            }
        }
        catch
        {
            Rollback(done);
            throw;
        }

        return done;
    }

    // A target may be a path vacated by an earlier move in the same list, so the order of moves matters.
    private static void EnsureTargetsAreFree(IReadOnlyList<FileMove> moves)
    {
        var vacated = moves.Select(move => Path.GetFullPath(move.From)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var occupied = moves.FirstOrDefault(
            move => !vacated.Contains(Path.GetFullPath(move.To)) && File.Exists(move.To));

        if (occupied is not null)
            throw new IOException($"File {Path.GetFileName(occupied.To)} already exists. Nothing was changed.");
    }

    private static void Rollback(List<FileMove> done)
    {
        foreach (var move in Enumerable.Reverse(done))
            File.Move(move.To, move.From);
    }
}