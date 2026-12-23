using MovieTools.Core.Collections;
using MovieTools.Core.Files;
using MovieTools.Core.IdFix;
using MovieTools.Core.Posters;

namespace MovieTools.Core.Unsorted;

public static class UnsortedService
{
    public static UnsortedReport Scan(IEnumerable<CollectionSource> sources, IEnumerable<string> ids)
    {
        var idList = ids.ToList();
        var files = new List<UnsortedFile>();
        var states = new Dictionary<string, CollectionState>();
        var skipped = new List<string>();

        foreach (var source in sources)
        {
            if (!TryRead(source, idList, out var state, out var names))
            {
                skipped.Add(source.Name);
                continue;
            }

            states[source.Name] = state;
            files.AddRange(UnmatchedFiles(source, names, idList));
        }

        return new UnsortedReport(files, states, skipped);
    }

    public static UnsortedOutcome Apply(IEnumerable<UnsortedRequest> requests, IEnumerable<string> movieLogIds)
    {
        var list = requests.ToList();
        var done = new List<UnsortedRequest>();
        var errors = new List<string>();

        var states = ReadStates(list, [.. movieLogIds], errors);
        if (errors.Count > 0)
            return new UnsortedOutcome(done, errors);

        var plan = UnsortedPlanner.Plan(list, states);
        if (!plan.IsValid)
        {
            errors.AddRange(plan.Items.Where(item => !item.IsValid)
                .Select(item => $"{item.Request.Source.Name}: {item.Request.FileName}: {item.Problem}"));
            return new UnsortedOutcome(done, errors);
        }

        MoveFiles(plan, list, done, errors);
        return new UnsortedOutcome(done, errors);
    }

    private static Dictionary<string, CollectionState> ReadStates(
        List<UnsortedRequest> requests, List<string> ids, List<string> errors)
    {
        var states = new Dictionary<string, CollectionState>();
        foreach (var source in requests.Select(request => request.Source).Distinct())
        {
            try
            {
                states[source.Name] = BuildState(source.Naming, ListNames(source.Folder), ids);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                errors.Add($"{source.Name}: {ex.Message}");
            }
        }

        return states;
    }

    // Each collection moves as a whole: a failure in one does not stop the others.
    private static void MoveFiles(
        UnsortedPlan plan, List<UnsortedRequest> requests, List<UnsortedRequest> done, List<string> errors)
    {
        foreach (var group in plan.Moves.GroupBy(move => move.Source))
        {
            try
            {
                FileMover.Apply([.. group.Select(move => move.Move)]);
                done.AddRange(requests.Where(request => request.Source == group.Key));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                errors.Add($"{group.Key.Name}: {ex.Message}");
            }
        }
    }

    public static bool IsInFolder(string folder, string path)
    {
        string? directory = Path.GetDirectoryName(Path.GetFullPath(path));

        return directory is not null && string.Equals(
            Path.TrimEndingDirectorySeparator(directory),
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(folder)),
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryRead(
        CollectionSource source, List<string> ids, out CollectionState state, out List<string> names)
    {
        state = null!;
        names = [];

        if (!Directory.Exists(source.Folder)) return false;

        try
        {
            names = ListNames(source.Folder);
            state = BuildState(source.Naming, names, ids);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    private static List<string> ListNames(string folder) =>
        [.. Directory.EnumerateFiles(folder).Select(path => Path.GetFileName(path)!)];

    private static CollectionState BuildState(CollectionNaming naming, List<string> names, IEnumerable<string> ids)
    {
        var files = names.Select(naming.Split).OfType<NamedFile>().ToList();
        var numbered = new List<PosterFile>();
        var unnumbered = new List<string>();

        if (naming.Numbered)
        {
            numbered.AddRange(files
                .Select(file => PosterFile.TryParse(file.Name, out var poster) ? poster : null)
                .OfType<PosterFile>());
            unnumbered.AddRange(files.Where(file => file.Prefix.Length == 0).Select(file => file.Name));
        }

        return new CollectionState(
            ids.ToHashSet(StringComparer.OrdinalIgnoreCase),
            files.Where(file => file.Id.Length > 0).Select(file => file.Id).ToHashSet(StringComparer.OrdinalIgnoreCase),
            names.ToHashSet(StringComparer.OrdinalIgnoreCase),
            numbered,
            unnumbered);
    }

    private static IEnumerable<UnsortedFile> UnmatchedFiles(CollectionSource source, List<string> names, List<string> ids)
    {
        var naming = source.Naming;
        return IdFixPlanner.Plan(names, naming, ids).Unresolved.Select(choice => new UnsortedFile(
            source.Name,
            Path.Combine(source.Folder, choice.OldName),
            choice.NewNames.Count > 0 ? naming.Split(choice.NewNames[0])?.Id : null));
    }
}