using System.Globalization;

namespace MovieTools.Core.Posters;

public record PlacementRowInput(string? Poster, string? Before, string? After);

public record PlacementRowCheck(CellCheck Poster, CellCheck Before, CellCheck After);

public record PlacementTableCheck(List<PlacementRowCheck> Rows, List<PosterPlacement> Placements)
{
    public bool HasErrors => Rows.Any(r => r.Poster.State == CellState.Error
                                        || r.Before.State == CellState.Error
                                        || r.After.State == CellState.Error);
}

public static class PlacementTableValidator
{
    public static PlacementTableCheck Check(IReadOnlyList<PlacementRowInput> rows, IReadOnlySet<int> existingNumbers)
    {
        RowCells[] cells = [.. rows.Select(_ => new RowCells())];
        var parsed = new PosterPlacement?[rows.Count];

        for (int i = 0; i < rows.Count; i++)
            parsed[i] = ParseRow(rows[i], existingNumbers, cells[i]);

        var valid = Enumerable.Range(0, rows.Count).Where(i => parsed[i] is not null).ToList();
        WarnAboutDuplicateRows(valid, parsed, cells);
        WarnAboutRepeatedPosters(valid, parsed, cells);
        WarnAboutMovedAnchors(valid, parsed, cells);

        return new PlacementTableCheck(
            [.. cells.Select(c => new PlacementRowCheck(c.Poster, c.Before, c.After))],
            [.. valid.Select(i => parsed[i]!)]);
    }

    private static PosterPlacement? ParseRow(PlacementRowInput input, IReadOnlySet<int> existing, RowCells cells)
    {
        string posterText = input.Poster?.Trim() ?? "";
        string beforeText = input.Before?.Trim() ?? "";
        string afterText = input.After?.Trim() ?? "";
        if (posterText.Length == 0 && beforeText.Length == 0 && afterText.Length == 0) return null;

        int? poster;
        (poster, cells.Poster) = ParseCell(posterText, existing);
        var (anchor, place) = ParseAnchor(beforeText, afterText, existing, cells);

        if (poster is not int posterNumber || anchor is not int anchorNumber) return null;

        if (posterNumber == anchorNumber)
        {
            var itself = new CellCheck(CellState.Error, "A poster cannot be placed next to itself.");
            if (place == Placement.Before) cells.Before = itself;
            else cells.After = itself;
            return null;
        }

        return new PosterPlacement(posterNumber, place, anchorNumber);
    }

    private static (int? Anchor, Placement Place) ParseAnchor(
        string beforeText, string afterText, IReadOnlySet<int> existing, RowCells cells)
    {
        bool hasBefore = beforeText.Length > 0;
        if (hasBefore == (afterText.Length > 0))
        {
            string message = hasBefore ? "Fill only one: Before or After." : "Fill Before or After.";
            cells.Before = cells.After = new CellCheck(CellState.Error, message);
            return (null, Placement.Before);
        }

        int? anchor;
        if (hasBefore)
        {
            (anchor, cells.Before) = ParseCell(beforeText, existing);
            return (anchor, Placement.Before);
        }

        (anchor, cells.After) = ParseCell(afterText, existing);
        return (anchor, Placement.After);
    }

    private static (int? Value, CellCheck Check) ParseCell(string text, IReadOnlySet<int> existing)
    {
        if (text.Length == 0)
            return (null, new CellCheck(CellState.Error, "Value is required."));

        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) || value < 1)
            return (null, new CellCheck(CellState.Error, "Enter a positive whole number."));

        if (!existing.Contains(value))
            return (null, new CellCheck(CellState.Error, "No poster with this number."));

        return (value, CellCheck.Valid);
    }

    private static void WarnAboutDuplicateRows(List<int> valid, PosterPlacement?[] parsed, RowCells[] cells)
    {
        foreach (var group in valid.GroupBy(i => parsed[i]!).Where(g => g.Count() > 1))
        {
            foreach (int row in group)
            {
                cells[row].Poster = Raise(cells[row].Poster, CellState.Warning, "Duplicate row.");
                cells[row].Before = Raise(cells[row].Before, CellState.Warning, "Duplicate row.");
                cells[row].After = Raise(cells[row].After, CellState.Warning, "Duplicate row.");
            }
        }
    }

    private static void WarnAboutRepeatedPosters(List<int> valid, PosterPlacement?[] parsed, RowCells[] cells)
    {
        foreach (var group in valid.GroupBy(i => parsed[i]!.Poster).Where(g => g.Count() > 1))
        {
            int last = group.Max();
            foreach (int row in group.Where(i => i != last))
                cells[row].Poster = Raise(cells[row].Poster, CellState.Warning,
                    $"Poster {group.Key} is moved again in row {last + 1}; the last move wins.");
        }
    }

    private static void WarnAboutMovedAnchors(List<int> valid, PosterPlacement?[] parsed, RowCells[] cells)
    {
        foreach (int row in valid)
        {
            int moved = parsed[row]!.Poster;
            int? earlierRow = valid
                .Where(i => i < row && parsed[i]!.Anchor == moved)
                .Select(i => (int?)i)
                .FirstOrDefault();
            if (earlierRow is not int earlier) continue;

            var placement = parsed[earlier]!;
            cells[row].Poster = Raise(cells[row].Poster, CellState.Warning,
                $"Row {earlier + 1} put {placement.Poster} next to {placement.Anchor}. Moving {placement.Anchor} " +
                $"leaves {placement.Poster} behind. To move both, put this row first.");
        }
    }

    private static CellCheck Raise(CellCheck current, CellState state, string message) =>
        state > current.State ? new CellCheck(state, message) : current;

    private sealed class RowCells
    {
        public CellCheck Poster { get; set; } = CellCheck.Valid;
        public CellCheck Before { get; set; } = CellCheck.Valid;
        public CellCheck After { get; set; } = CellCheck.Valid;
    }
}