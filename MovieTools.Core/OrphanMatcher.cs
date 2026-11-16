namespace MovieTools.Core;

public record OrphanMatch(string File, List<string> Candidates);

public static class OrphanMatcher
{
    public static List<OrphanMatch> Match(ScanResult scan)
    {
        var byKey = scan.Missing
            .GroupBy(Key)
            .ToDictionary(g => g.Key, g => g.ToList());

        return scan.Orphans.Select(file =>
        {
            var key = Key(file);

            if (byKey.TryGetValue(key, out var found))
                return new OrphanMatch(file, found);

            // запасной вариант: лишняя первая "f" (как в f-f_...)
            if (key.StartsWith("ff") && byKey.TryGetValue(key[1..], out found))
                return new OrphanMatch(file, found);

            return new OrphanMatch(file, []);
        }).ToList();
    }

    private static string Key(string s) =>
        new(s.ToLowerInvariant()
            .Replace('ё', 'е')
            .Where(char.IsLetterOrDigit)
            .ToArray());
}