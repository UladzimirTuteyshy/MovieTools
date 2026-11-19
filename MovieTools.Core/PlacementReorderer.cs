namespace MovieTools.Core;

/// <summary>
/// Перестановка «сверху вниз»: каждая строка ставит постер сразу перед или после другого постера
/// в том порядке, который сложился после предыдущих строк. Постеры задаются исходными номерами файлов,
/// поэтому номера между строками не сдвигаются.
/// </summary>
public static class PlacementReorderer
{
    /// <summary>Итоговый порядок постеров (с исходными номерами).</summary>
    public static List<PosterFile> Reorder(IEnumerable<PosterFile> files, IEnumerable<PosterPlacement> placements)
    {
        var order = files.OrderBy(f => f.Number).ToList();
        CheckFiles(order);
        var byNumber = order.ToDictionary(f => f.Number);

        foreach (var placement in placements)
        {
            if (!byNumber.TryGetValue(placement.Poster, out var poster))
                throw new ArgumentException($"No poster with number {placement.Poster} in the folder.");
            if (!byNumber.TryGetValue(placement.Anchor, out var anchor))
                throw new ArgumentException($"No poster with number {placement.Anchor} in the folder.");
            if (placement.Poster == placement.Anchor)
                throw new ArgumentException($"Poster {placement.Poster} cannot be placed next to itself.");

            order.Remove(poster);
            int index = order.IndexOf(anchor);
            order.Insert(placement.Place == Placement.Before ? index : index + 1, poster);
        }

        return order;
    }

    /// <summary>Что переименовать: только файлы, у которых новый номер отличается от старого.</summary>
    public static List<PosterRename> Plan(IEnumerable<PosterFile> files, IEnumerable<PosterPlacement> placements)
    {
        var order = Reorder(files, placements);
        var renames = new List<PosterRename>();

        for (int i = 0; i < order.Count; i++)
        {
            int newNumber = i + 1;
            if (order[i].Number != newNumber)
                renames.Add(new PosterRename(order[i], order[i] with { Number = newNumber }));
        }
        return renames;
    }

    private static void CheckFiles(List<PosterFile> order)
    {
        var dupNumber = order.GroupBy(f => f.Number).FirstOrDefault(g => g.Count() > 1);
        if (dupNumber != null)
            throw new InvalidOperationException($"Two files have the number {dupNumber.Key}.");

        var dupName = order.GroupBy(f => f.Rest, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (dupName != null)
            throw new InvalidOperationException($"File \"{dupName.Key}\" appears twice.");
    }
}