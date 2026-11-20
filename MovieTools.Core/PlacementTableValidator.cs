using System.Globalization;

namespace MovieTools.Core;

/// <summary>Текст трёх ячеек строки таблицы как есть.</summary>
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
        int n = rows.Count;
        var poster = Enumerable.Repeat(CellCheck.Valid, n).ToArray();
        var before = Enumerable.Repeat(CellCheck.Valid, n).ToArray();
        var after = Enumerable.Repeat(CellCheck.Valid, n).ToArray();
        var parsed = new PosterPlacement?[n]; // заполняется только для строк без ошибок

        // 1. каждая строка отдельно
        for (int i = 0; i < n; i++)
        {
            string posterText = rows[i].Poster?.Trim() ?? "";
            string beforeText = rows[i].Before?.Trim() ?? "";
            string afterText = rows[i].After?.Trim() ?? "";
            if (posterText.Length == 0 && beforeText.Length == 0 && afterText.Length == 0) continue; // пустая строка

            int? posterValue;
            (posterValue, poster[i]) = ParseCell(posterText, existingNumbers);

            int? anchorValue = null;
            var place = Placement.Before;

            if (beforeText.Length > 0 && afterText.Length > 0)
            {
                before[i] = after[i] = new CellCheck(CellState.Error, "Fill only one: Before or After.");
            }
            else if (beforeText.Length == 0 && afterText.Length == 0)
            {
                before[i] = after[i] = new CellCheck(CellState.Error, "Fill Before or After.");
            }
            else if (beforeText.Length > 0)
            {
                (anchorValue, before[i]) = ParseCell(beforeText, existingNumbers);
            }
            else
            {
                place = Placement.After;
                (anchorValue, after[i]) = ParseCell(afterText, existingNumbers);
            }

            if (posterValue is not int p || anchorValue is not int a) continue;

            if (p == a)
            {
                var itself = new CellCheck(CellState.Error, "A poster cannot be placed next to itself.");
                if (place == Placement.Before) before[i] = itself; else after[i] = itself;
                continue;
            }

            parsed[i] = new PosterPlacement(p, place, a);
        }

        var valid = Enumerable.Range(0, n).Where(i => parsed[i] is not null).ToList();

        // жёлтое: полностью одинаковые строки подсвечиваются целиком
        foreach (var group in valid.GroupBy(i => parsed[i]!).Where(g => g.Count() > 1))
        {
            foreach (int i in group)
            {
                poster[i] = Raise(poster[i], CellState.Warning, "Duplicate row.");
                before[i] = Raise(before[i], CellState.Warning, "Duplicate row.");
                after[i] = Raise(after[i], CellState.Warning, "Duplicate row.");
            }
        }

        // 2. жёлтое: постер переносится в нескольких строках, побеждает последняя
        foreach (var group in valid.GroupBy(i => parsed[i]!.Poster).Where(g => g.Count() > 1))
        {
            int last = group.Max();
            foreach (int i in group.Where(i => i != last))
                poster[i] = Raise(poster[i], CellState.Warning,
                    $"Poster {group.Key} is moved again in row {last + 1}; the last move wins.");
        }

        // 3. жёлтое: поздняя строка двигает постер, рядом с которым ранее ставили другой
        foreach (int j in valid)
        {
            foreach (int i in valid.Where(i => i < j && parsed[i]!.Anchor == parsed[j]!.Poster))
            {
                var early = parsed[i]!;
                poster[j] = Raise(poster[j], CellState.Warning,
                    $"Row {i + 1} put {early.Poster} next to {early.Anchor}. Moving {early.Anchor} " +
                    $"leaves {early.Poster} behind. To move both, put this row first.");
                break;
            }
        }

        var checks = Enumerable.Range(0, n)
            .Select(i => new PlacementRowCheck(poster[i], before[i], after[i]))
            .ToList();
        var placements = valid.Select(i => parsed[i]!).ToList();

        return new PlacementTableCheck(checks, placements);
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

    // более серьёзное состояние вытесняет менее серьёзное, наоборот нет
    private static CellCheck Raise(CellCheck current, CellState state, string message) =>
        state > current.State ? new CellCheck(state, message) : current;
}