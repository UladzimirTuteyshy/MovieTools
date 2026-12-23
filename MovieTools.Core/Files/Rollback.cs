namespace MovieTools.Core.Files;

public static class Rollback
{
    /// <summary>Undoes every step, even after one of them fails. Returns the steps that could not be undone.</summary>
    public static List<T> Run<T>(IEnumerable<T> steps, Action<T> undo)
    {
        var failed = new List<T>();
        foreach (T step in steps)
        {
            try
            {
                undo(step);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                failed.Add(step);
            }
        }

        return failed;
    }

    public static IOException Failure(Exception cause, IEnumerable<string> names) =>
        new($"{cause.Message} Could not be restored: {string.Join(", ", names)}.", cause);
}