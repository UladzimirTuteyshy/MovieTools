namespace MovieTools.Core.Posters;

public enum CellState { Ok, Warning, Error }

public record CellCheck(CellState State, string? Message = null)
{
    public static readonly CellCheck Valid = new(CellState.Ok);
}