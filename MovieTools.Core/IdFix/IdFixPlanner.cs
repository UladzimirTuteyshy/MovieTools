using MovieTools.Core.Collections;

namespace MovieTools.Core.IdFix;

public record IdFixMatch(string OldName, string NewName, int Distance);

public record IdFixChoice(string OldName, List<string> NewNames);

public record IdFixPlan(List<IdFixMatch> Confident, List<IdFixChoice> Unresolved);

public static class IdFixPlanner
{
    private const int MaxChoices = 5;

    private record Candidate(string Id, int Distance);

    private record Claim(string Orphan, string Id, int Distance);

    public static IdFixPlan Plan(IEnumerable<string> fileNames, CollectionNaming naming, IEnumerable<string> ids)
    {
        var filesById = fileNames
            .Select(naming.Split)
            .OfType<NamedFile>()
            .Where(file => file.Id.Length > 0)
            .ToLookup(file => file.Id, StringComparer.OrdinalIgnoreCase);

        var scan = CollectionFolder.Compare(filesById.Select(group => group.Key), ids);
        var candidates = FindCandidates(scan);
        var claims = candidates
            .SelectMany(entry => entry.Value.Select(c => new Claim(entry.Key, c.Id, c.Distance)))
            .ToLookup(claim => claim.Id, StringComparer.OrdinalIgnoreCase);

        var confident = new List<IdFixMatch>();
        var unresolved = new List<IdFixChoice>();

        foreach (var (orphan, list) in candidates)
        {
            var files = filesById[orphan].ToList();
            bool certain = IsClosestPair(list, files.Count, claims);

            foreach (var file in files)
            {
                if (certain)
                    confident.Add(new IdFixMatch(file.Name, NameWith(file, list[0].Id), list[0].Distance));
                else
                    unresolved.Add(new IdFixChoice(file.Name, [.. list.Take(MaxChoices).Select(c => NameWith(file, c.Id))]));
            }
        }

        return new IdFixPlan(
            [.. confident.OrderBy(match => match.OldName, StringComparer.OrdinalIgnoreCase)],
            [.. unresolved.OrderBy(choice => choice.OldName, StringComparer.OrdinalIgnoreCase)]);
    }

    private static Dictionary<string, List<Candidate>> FindCandidates(ScanResult scan)
    {
        var missing = scan.Missing.Select(id => (Id: id, Key: IdSimilarity.Key(id))).ToList();

        return scan.Orphans.ToDictionary(
            orphan => orphan,
            orphan =>
            {
                string key = IdSimilarity.Key(orphan);
                return missing
                    .Select(m => (m.Id, Distance: IdSimilarity.Distance(key, m.Key)))
                    .Where(m => m.Distance is not null)
                    .Select(m => new Candidate(m.Id, m.Distance!.Value))
                    .OrderBy(c => c.Distance)
                    .ThenBy(c => c.Id, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            },
            StringComparer.OrdinalIgnoreCase);
    }

    private static bool IsClosestPair(List<Candidate> list, int fileCount, ILookup<string, Claim> claims)
    {
        if (list.Count == 0 || fileCount != 1) return false;

        var best = list[0];
        if (list.Count > 1 && list[1].Distance == best.Distance) return false;

        var rivals = claims[best.Id].ToList();
        int closest = rivals.Min(claim => claim.Distance);

        return closest == best.Distance && rivals.Count(claim => claim.Distance == closest) == 1;
    }

    private static string NameWith(NamedFile file, string id) => (file with { Id = id }).Name;
}