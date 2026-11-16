using System.Globalization;

namespace MovieTools.Core;

public enum CellState { Ok, Warning, Error }

public record CellCheck(CellState State, string? Message = null)
{
    public static readonly CellCheck Valid = new(CellState.Ok);
}

/// <summary>Текст двух ячеек строки таблицы как есть.</summary>
public record RowInput(string? From, string? To);

public record RowCheck(CellCheck From, CellCheck To);

public record MoveTableCheck(List<RowCheck> Rows, List<PosterMove> Moves)
{
    public bool HasErrors => Rows.Any(r => r.From.State == CellState.Error || r.To.State == CellState.Error);
}

public static class MoveTableValidator
{
    public static MoveTableCheck Check(IReadOnlyList<RowInput> rows, IReadOnlySet<int> existingNumbers)
    {
        int n = rows.Count;
        var from = Enumerable.Repeat(CellCheck.Valid, n).ToArray();
        var to = Enumerable.Repeat(CellCheck.Valid, n).ToArray();
        var fromValue = new int?[n];
        var toValue = new int?[n];

        // 1. проверка каждой строки отдельно
        for (int i = 0; i < n; i++)
        {
            var fromText = rows[i].From?.Trim() ?? "";
            var toText = rows[i].To?.Trim() ?? "";
            if (fromText.Length == 0 && toText.Length == 0) continue; // пустая строка

            (fromValue[i], from[i]) = ParseCell(fromText);
            (toValue[i], to[i]) = ParseCell(toText);

            if (fromValue[i] is int f && !existingNumbers.Contains(f))
                from[i] = new CellCheck(CellState.Error, "No poster with this number.");
        }

        // 2. строки, где обе ячейки корректны: только их можно сравнивать между собой
        var usable = Enumerable.Range(0, n)
            .Where(i => fromValue[i] is not null && toValue[i] is not null
                        && from[i].State != CellState.Error && to[i].State != CellState.Error)
            .ToList();

        foreach (var group in usable.GroupBy(i => fromValue[i]!.Value).Where(g => g.Count() > 1))
        {
            bool conflicting = group.Select(i => toValue[i]).Distinct().Count() > 1;

            foreach (int i in group)
            {
                if (conflicting)
                {
                    from[i] = Raise(from[i], CellState.Error, $"Poster {group.Key} is moved to several places.");
                }
                else
                {
                    from[i] = Raise(from[i], CellState.Warning, "Duplicate row.");
                    to[i] = Raise(to[i], CellState.Warning, "Duplicate row.");
                }
            }
        }

        foreach (int i in usable.Where(i => fromValue[i] == toValue[i]))
        {
            from[i] = Raise(from[i], CellState.Warning, "From equals To: nothing to move.");
            to[i] = Raise(to[i], CellState.Warning, "From equals To: nothing to move.");
        }

        // взаимный обмен соседей (7|8 и 8|7): результат как у одной строки, вторая лишняя
        foreach (int j in usable)
        {
            foreach (int i in usable.Where(i => i < j))
            {
                int lo = Math.Min(fromValue[i]!.Value, toValue[i]!.Value);
                int hi = Math.Max(fromValue[i]!.Value, toValue[i]!.Value);

                bool mutual = fromValue[i] == toValue[j] && toValue[i] == fromValue[j] && lo != hi;
                bool neighbours = !existingNumbers.Any(num => num > lo && num < hi);

                if (mutual && neighbours)
                {
                    from[j] = Raise(from[j], CellState.Warning, "Same swap as an earlier row.");
                    to[j] = Raise(to[j], CellState.Warning, "Same swap as an earlier row.");
                }
            }
        }

        // 3. готовые перестановки: только из строк без ошибок и без пустых действий
        var moves = usable
            .Where(i => from[i].State != CellState.Error && to[i].State != CellState.Error
                        && fromValue[i] != toValue[i])
            .Select(i => new PosterMove(fromValue[i]!.Value, toValue[i]!.Value))
            .Distinct()
            .ToList();

        var result = Enumerable.Range(0, n).Select(i => new RowCheck(from[i], to[i])).ToList();
        return new MoveTableCheck(result, moves);
    }

    private static (int? Value, CellCheck Check) ParseCell(string text)
    {
        if (text.Length == 0)
            return (null, new CellCheck(CellState.Error, "Value is required."));

        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) || value < 1)
            return (null, new CellCheck(CellState.Error, "Enter a positive whole number."));

        return (value, CellCheck.Valid);
    }

    // более серьёзное состояние вытесняет менее серьёзное, наоборот нет
    private static CellCheck Raise(CellCheck current, CellState state, string message) =>
        state > current.State ? new CellCheck(state, message) : current;
}