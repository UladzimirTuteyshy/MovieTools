namespace MovieTools.Core.Collections;

public class CreationQueue
{
    private readonly List<string> _queued = [];
    private List<string> _missing = [];

    public IReadOnlyList<string> Queued => _queued;

    public List<string> Available => [.. _missing.Where(id => !IsQueued(id))];

    public void Update(IEnumerable<string> missing)
    {
        _missing = [.. missing];
        _queued.RemoveAll(id => !IsMissing(id));
    }

    public bool Add(string id)
    {
        if (!IsMissing(id) || IsQueued(id)) return false;

        _queued.Add(_missing.First(m => Same(m, id)));
        return true;
    }

    public void AddAll() => _queued.AddRange(Available);

    public void Remove(IEnumerable<string> ids)
    {
        var set = ids.ToHashSet(StringComparer.OrdinalIgnoreCase);
        _queued.RemoveAll(set.Contains);
    }

    public void Clear() => _queued.Clear();

    private bool IsMissing(string id) => _missing.Any(m => Same(m, id));

    private bool IsQueued(string id) => _queued.Any(q => Same(q, id));

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}