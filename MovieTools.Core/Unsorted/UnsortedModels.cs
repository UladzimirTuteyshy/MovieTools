using MovieTools.Core.Collections;
using MovieTools.Core.Files;
using MovieTools.Core.Posters;

namespace MovieTools.Core.Unsorted;

public record UnsortedFile(string Collection, string FullPath, string? Suggested)
{
    public string Name => Path.GetFileName(FullPath);
}

public record UnsortedRequest(CollectionSource Source, string FullPath, string Id, int? Number = null)
{
    public string FileName => Path.GetFileName(FullPath);
}

public record UnsortedItem(UnsortedRequest Request, string NewName, int? PosterNumber, string? Problem)
{
    public bool IsValid => Problem is null;
}

public record CollectionMove(CollectionSource Source, FileMove Move);

public record UnsortedPlan(List<UnsortedItem> Items, List<CollectionMove> Moves)
{
    public bool IsValid => Items.All(item => item.IsValid);
}

public record CollectionState(
    HashSet<string> KnownIds,
    HashSet<string> UsedIds,
    HashSet<string> FileNames,
    List<PosterFile> NumberedPosters,
    List<string> UnnumberedPosters)
{
    public List<string> GetAvailableIds() =>
    [.. KnownIds.Where(id => !UsedIds.Contains(id)).Order(StringComparer.OrdinalIgnoreCase)];

    public int GetNextNumber() => NumberedPosters.Select(poster => poster.Number).DefaultIfEmpty(0).Max() + 1;

    public bool HasDuplicateNumbers =>
        NumberedPosters.GroupBy(poster => poster.Number).Any(group => group.Count() > 1);

    public bool HasGaps =>
        NumberedPosters.Count > 0
        && NumberedPosters.Max(poster => poster.Number) != NumberedPosters.Select(poster => poster.Number).Distinct().Count();

    public bool HasDuplicateTails =>
        NumberedPosters.GroupBy(poster => poster.Tail, StringComparer.OrdinalIgnoreCase).Any(group => group.Count() > 1);
}

public record UnsortedReport(
    List<UnsortedFile> Files, Dictionary<string, CollectionState> States, List<string> Skipped);

public record UnsortedOutcome(List<UnsortedRequest> Done, List<string> Errors)
{
    public int Moved => Done.Count;
}