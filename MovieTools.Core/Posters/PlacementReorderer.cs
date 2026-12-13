using MovieTools.Core.Files;

namespace MovieTools.Core.Posters;

/// <summary>
/// Applies placements top to bottom: each row puts a poster right before or after another one
/// in the order left by the previous rows. Posters are addressed by their original numbers.
/// </summary>
public static class PlacementReorderer
{
    public static List<PosterFile> Reorder(IEnumerable<PosterFile> files, IEnumerable<PosterPlacement> placements)
    {
        var order = files.OrderBy(f => f.Number).ToList();
        EnsureUnique(order);
        var byNumber = order.ToDictionary(f => f.Number);

        foreach (var (posterNumber, place, anchorNumber) in placements)
        {
            var poster = Find(byNumber, posterNumber);
            var anchor = Find(byNumber, anchorNumber);
            if (posterNumber == anchorNumber)
                throw new ArgumentException($"Poster {posterNumber} cannot be placed next to itself.");

            order.Remove(poster);
            int index = order.IndexOf(anchor);
            order.Insert(place == Placement.Before ? index : index + 1, poster);
        }

        return order;
    }

    public static List<FileRename> Plan(IEnumerable<PosterFile> files, IEnumerable<PosterPlacement> placements)
    {
        var order = Reorder(files, placements);
        var renames = new List<FileRename>();

        for (int i = 0; i < order.Count; i++)
        {
            var target = order[i] with { Number = i + 1 };
            if (target != order[i])
                renames.Add(new FileRename(order[i].FileName, target.FileName));
        }

        return renames;
    }

    private static PosterFile Find(Dictionary<int, PosterFile> byNumber, int number) =>
        byNumber.TryGetValue(number, out var file)
            ? file
            : throw new ArgumentException($"No poster with number {number} in the folder.");

    private static void EnsureUnique(List<PosterFile> files)
    {
        var sameNumber = files.GroupBy(f => f.Number).FirstOrDefault(g => g.Count() > 1);
        if (sameNumber is not null)
            throw new InvalidOperationException($"Two files have the number {sameNumber.Key}.");

        var sameTail = files.GroupBy(f => f.Tail, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (sameTail is not null)
            throw new InvalidOperationException($"File \"{sameTail.Key}\" appears twice.");
    }
}