namespace MovieTools.Core;

public static class PosterReorderer
{
    private const int EndKey = int.MaxValue; // якорь «в конец ряда»

    /// <summary>Итоговый порядок постеров (с исходными номерами).</summary>
    public static List<PosterFile> Reorder(IEnumerable<PosterFile> files, IEnumerable<PosterMove> moves)
    {
        var ordered = files.OrderBy(f => f.Number).ToList();
        CheckFiles(ordered);
        var byNumber = ordered.ToDictionary(f => f.Number);

        var rows = PrepareMoves(moves, byNumber);
        var movedNumbers = rows.Select(m => m.From).ToHashSet();
        var baseRow = ordered.Where(f => !movedNumbers.Contains(f.Number)).ToList();

        // якорь -> кого вставить перед ним: сначала по To, при равенстве по порядку строк
        var groups = rows
            .Select((move, row) => (Move: move, Row: row, Anchor: FindAnchor(baseRow, move)))
            .GroupBy(x => x.Anchor)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(x => x.Move.To).ThenBy(x => x.Row)
                      .Select(x => byNumber[x.Move.From]).ToList());

        var result = new List<PosterFile>(ordered.Count);
        foreach (var file in baseRow)
        {
            if (groups.TryGetValue(file.Number, out var before))
                result.AddRange(before);
            result.Add(file);
        }
        if (groups.TryGetValue(EndKey, out var tail))
            result.AddRange(tail);

        return result;
    }

    /// <summary>Что переименовать: только файлы, у которых новый номер отличается от старого.</summary>
    public static List<PosterRename> Plan(IEnumerable<PosterFile> files, IEnumerable<PosterMove> moves)
    {
        var order = Reorder(files, moves);
        var renames = new List<PosterRename>();

        for (int i = 0; i < order.Count; i++)
        {
            int newNumber = i + 1;
            if (order[i].Number != newNumber)
                renames.Add(new PosterRename(order[i], order[i] with { Number = newNumber }));
        }
        return renames;
    }

    // первый неперемещаемый постер с номером >= To; нет такого -> в конец
    // вперёд (From < To): после постера To, то есть перед первым неперемещаемым с номером > To
    // назад (From > To): перед постером To
    private static int FindAnchor(List<PosterFile> baseRow, PosterMove move)
    {
        int limit = move.From < move.To ? move.To + 1 : move.To;
        return baseRow.FirstOrDefault(f => f.Number >= limit)?.Number ?? EndKey;
    }

    private static List<PosterMove> PrepareMoves(IEnumerable<PosterMove> moves, Dictionary<int, PosterFile> byNumber)
    {
        var unique = moves.Distinct().ToList(); // одинаковые строки схлопываются

        foreach (var m in unique)
        {
            if (!byNumber.ContainsKey(m.From))
                throw new ArgumentException($"No poster with number {m.From} in the folder.");
            if (m.To < 1)
                throw new ArgumentException($"Invalid number {m.To}.");
        }

        var conflict = unique.GroupBy(m => m.From).FirstOrDefault(g => g.Count() > 1);
        if (conflict != null)
            throw new ArgumentException($"Poster {conflict.Key} is moved to several places.");

        return [.. unique.Where(m => m.From != m.To)]; // From == To ничего не меняет
    }

    private static void CheckFiles(List<PosterFile> ordered)
    {
        var dupNumber = ordered.GroupBy(f => f.Number).FirstOrDefault(g => g.Count() > 1);
        if (dupNumber != null)
            throw new InvalidOperationException($"Two files have the number {dupNumber.Key}.");

        var dupName = ordered.GroupBy(f => f.Rest, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (dupName != null)
            throw new InvalidOperationException($"File \"{dupName.Key}\" appears twice.");
    }
}