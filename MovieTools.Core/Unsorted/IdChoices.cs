namespace MovieTools.Core.Unsorted;

public static class IdChoices
{
    /// <summary>For each row, the ids it can choose: those no other row has taken, and its own.</summary>
    public static List<List<string>> For(IReadOnlyList<string> available, IReadOnlyList<string?> chosen)
    {
        var comparer = StringComparer.OrdinalIgnoreCase;
        var taken = chosen.Where(id => !string.IsNullOrEmpty(id))
            .CountBy(id => id!, comparer)
            .ToDictionary(comparer);

        return [.. chosen.Select(ChoicesFor)];

        List<string> ChoicesFor(string? own)
        {
            List<string> allowed =
            [
                .. available.Where(id =>
                    !taken.TryGetValue(id, out int count) || (count == 1 && comparer.Equals(id, own)))
            ];
            if (!string.IsNullOrEmpty(own) && !allowed.Contains(own, comparer)) allowed.Add(own);
            return allowed;
        }
    }
}