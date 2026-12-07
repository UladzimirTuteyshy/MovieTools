namespace MovieTools.Core;

public record UnsortedFile(string Collection, string FullPath, string? Suggested)
{
    public string Name => Path.GetFileName(FullPath);
}

public record UnsortedReport(
    List<UnsortedFile> Files,
    Dictionary<string, List<string>> AvailableIds,
    Dictionary<string, int> NextNumbers,
    List<string> Skipped);

public record UnsortedAssignment(CollectionSource Source, string FullPath, string Id);

public record UnsortedTarget(UnsortedAssignment Assignment, string NewName);

public record UnsortedOutcome(List<UnsortedAssignment> Done, List<string> Errors)
{
    public int Moved => Done.Count;
}

public static class UnsortedService
{
    public static UnsortedReport Scan(IEnumerable<CollectionSource> sources, IEnumerable<string> ids)
    {
        var idList = ids.ToList();
        var files = new List<UnsortedFile>();
        var available = new Dictionary<string, List<string>>();
        var nextNumbers = new Dictionary<string, int>();
        var skipped = new List<string>();

        foreach (var source in sources)
        {
            if (!IdFixService.TryListNames(source.Folder, out var names))
            {
                skipped.Add(source.Name);
                continue;
            }

            var naming = source.Naming;
            var existingIds = names.Select(naming.Split)
                .OfType<NamedFile>()
                .Where(file => file.Id.Length > 0)
                .Select(file => file.Id);

            available[source.Name] = CollectionFolder.Compare(existingIds, idList).Missing;
            nextNumbers[source.Name] = naming.Numbered ? NextNumber(naming, names) : 0;

            var plan = IdFixPlanner.Plan(names, naming, idList);
            files.AddRange(plan.Unresolved.Select(choice => new UnsortedFile(
                source.Name,
                Path.Combine(source.Folder, choice.OldName),
                choice.NewNames.Count > 0 ? naming.Split(choice.NewNames[0])?.Id : null)));
        }

        return new UnsortedReport(files, available, nextNumbers, skipped);
    }

    public static List<UnsortedTarget> Targets(IEnumerable<UnsortedAssignment> assignments, int nextNumber)
    {
        var targets = new List<UnsortedTarget>();

        foreach (var assignment in assignments)
        {
            var naming = assignment.Source.Naming;
            string fileName = Path.GetFileName(assignment.FullPath);
            var file = naming.Split(fileName)
                ?? throw new ArgumentException($"{fileName} is not a {naming.Extension} file.");

            string prefix = naming.Numbered && file.Prefix.Length == 0
                ? new PosterFile(nextNumber++, "").FileName
                : file.Prefix;

            targets.Add(new UnsortedTarget(assignment, prefix + assignment.Id + file.Extension));
        }

        return targets;
    }

    public static UnsortedOutcome Apply(IEnumerable<UnsortedAssignment> assignments)
    {
        var done = new List<UnsortedAssignment>();
        var errors = new List<string>();

        foreach (var group in assignments.GroupBy(assignment => assignment.Source))
        {
            var source = group.Key;
            var list = group.ToList();

            try
            {
                EnsureValid(list);
                int next = source.Naming.Numbered ? NextNumber(source.Naming, ListNames(source.Folder)) : 0;

                var moves = Targets(list, next)
                    .Select(target => new FileMove(target.Assignment.FullPath, Path.Combine(source.Folder, target.NewName)))
                    .ToList();

                new FileMover().Apply(moves);
                done.AddRange(list);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                errors.Add($"{source.Name}: {ex.Message}");
            }
        }

        return new UnsortedOutcome(done, errors);
    }

    private static void EnsureValid(List<UnsortedAssignment> assignments)
    {
        var invalid = assignments.FirstOrDefault(
            assignment => assignment.Id.Length == 0 || assignment.Id.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0);
        if (invalid is not null)
            throw new ArgumentException($"\"{invalid.Id}\" cannot be used as a file name.");

        var duplicate = assignments.GroupBy(assignment => assignment.Id, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new ArgumentException($"Two files cannot get the same id \"{duplicate.Key}\".");
    }

    private static IEnumerable<string> ListNames(string folder) =>
        Directory.EnumerateFiles(folder).Select(path => Path.GetFileName(path)!);

    private static int NextNumber(CollectionNaming naming, IEnumerable<string> names) =>
        names.Select(naming.Split)
            .OfType<NamedFile>()
            .Select(file => PosterFile.TryParse(file.Name, out var poster) ? poster.Number : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;
}