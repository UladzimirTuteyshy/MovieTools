using System.Text;

namespace MovieTools.Core.IdFix;

public static class IdSimilarity
{
    public const int MaxDistance = 3;
    public const int MinSimilarityPercent = 80;

    public static string Key(string id)
    {
        var key = new StringBuilder(id.Length);
        foreach (char c in id.Normalize(NormalizationForm.FormD))
        {
            if (char.IsLetterOrDigit(c))
                key.Append(char.ToLowerInvariant(c));
        }

        return key.ToString();
    }

    public static int? Distance(string firstKey, string secondKey)
    {
        if (firstKey.Length == 0 || secondKey.Length == 0) return null;
        if (!SameKind(firstKey, secondKey) || !SameYear(firstKey, secondKey)) return null;
        if (Math.Abs(firstKey.Length - secondKey.Length) > MaxDistance) return null;

        int distance = Levenshtein(firstKey, secondKey);
        int longest = Math.Max(firstKey.Length, secondKey.Length);
        bool similarEnough = (longest - distance) * 100 >= MinSimilarityPercent * longest;

        return distance <= MaxDistance && similarEnough ? distance : null;
    }

    private static bool SameKind(string first, string second) =>
        !(IsKind(first[0]) && IsKind(second[0])) || first[0] == second[0];

    private static bool IsKind(char c) => c is 'f' or 's';

    private static bool SameYear(string first, string second) =>
        !(HasYear(first) && HasYear(second)) || first[^4..] == second[^4..];

    private static bool HasYear(string key) => key.Length >= 4 && key[^4..].All(char.IsAsciiDigit);

    private static int Levenshtein(string first, string second)
    {
        var previous = new int[second.Length + 1];
        var current = new int[second.Length + 1];
        for (int j = 0; j <= second.Length; j++)
            previous[j] = j;

        for (int i = 1; i <= first.Length; i++)
        {
            current[0] = i;
            for (int j = 1; j <= second.Length; j++)
            {
                int cost = first[i - 1] == second[j - 1] ? 0 : 1;
                current[j] = Math.Min(Math.Min(current[j - 1] + 1, previous[j] + 1), previous[j - 1] + cost);
            }

            (previous, current) = (current, previous);
        }

        return previous[second.Length];
    }
}