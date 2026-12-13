namespace MovieTools.Core.Playlists;

public record AddResult(int Added, List<string> Duplicates);

public class TrackList
{
    private readonly List<string> _tracks;
    private List<string> _saved;

    public TrackList(IEnumerable<string> tracks)
    {
        _tracks = [.. Unique(tracks)];
        _saved = [.. _tracks];
    }

    public IReadOnlyList<string> Tracks => _tracks;

    public bool IsDirty => !_tracks.SequenceEqual(_saved);

    public AddResult Add(IEnumerable<string> paths)
    {
        var known = _tracks.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var added = new List<string>();
        var duplicates = new List<string>();

        foreach (string path in Unique(paths))
            (known.Add(path) ? added : duplicates).Add(path);

        _tracks.AddRange(added);
        return new AddResult(added.Count, duplicates);
    }

    public void Remove(IEnumerable<int> indexes)
    {
        var valid = Valid(indexes);
        for (int i = valid.Count - 1; i >= 0; i--)
            _tracks.RemoveAt(valid[i]);
    }

    public List<int> MoveUp(IEnumerable<int> indexes)
    {
        var selected = Valid(indexes);
        var moved = new List<int>(selected.Count);
        int floor = 0;

        foreach (int index in selected)
        {
            if (index == floor)
            {
                moved.Add(index);
                floor++;
                continue;
            }

            Swap(index, index - 1);
            moved.Add(index - 1);
            floor = index;
        }

        return moved;
    }

    public List<int> MoveDown(IEnumerable<int> indexes)
    {
        var selected = Valid(indexes);
        var moved = new List<int>(selected.Count);
        int ceiling = _tracks.Count - 1;

        for (int i = selected.Count - 1; i >= 0; i--)
        {
            int index = selected[i];
            if (index == ceiling)
            {
                moved.Add(index);
                ceiling--;
                continue;
            }

            Swap(index, index + 1);
            moved.Add(index + 1);
            ceiling = index;
        }

        moved.Reverse();
        return moved;
    }

    public void MarkSaved() => _saved = [.. _tracks];

    private static IEnumerable<string> Unique(IEnumerable<string> paths) =>
        paths.Select(path => path.Trim())
            .Where(path => path.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase);

    private List<int> Valid(IEnumerable<int> indexes) =>
        [.. indexes.Where(index => (uint)index < (uint)_tracks.Count).Distinct().Order()];

    private void Swap(int first, int second) =>
        (_tracks[first], _tracks[second]) = (_tracks[second], _tracks[first]);
}