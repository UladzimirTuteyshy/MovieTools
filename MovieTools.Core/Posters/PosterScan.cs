namespace MovieTools.Core.Posters;

public record PosterScan(List<PosterFile> Files, List<string> Unnumbered, List<int> DuplicateNumbers)
{
    public bool CanEdit => Unnumbered.Count == 0 && DuplicateNumbers.Count == 0;
    public int Count => Files.Count + Unnumbered.Count;
}