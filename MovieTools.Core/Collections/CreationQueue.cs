namespace MovieTools.Core.Collections;

public class CreationQueue
{
    private readonly List<string> _queued = [];
    private List<string> _missing = [];

    public IReadOnlyList<string> Queued => _queued;

    public List<string> GetAvailable()
    {
        var queued = _queued.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return [.. _missing.Where(id => !queued.Contains(id))];
    }

    public void Update(IEnumerable<string> missing)
    {
        _missing = [.. missing];

        var stillMissing = _missing.ToHashSet(StringComparer.OrdinalIgnoreCase);
        _queued.RemoveAll(id => !stillMissing.Contains(id));
    }

    public bool Add(string id)
    {
        if (_queued.Contains(id, StringComparer.OrdinalIgnoreCase)) return false;

        string? found = _missing.Find(missing => string.Equals(missing, id, StringComparison.OrdinalIgnoreCase));
        if (found is null) return false;

        _queued.Add(found);
        return true;
    }

    public void AddAll() => _queued.AddRange(GetAvailable());

    public void Remove(IEnumerable<string> ids)
    {
        var set = ids.ToHashSet(StringComparer.OrdinalIgnoreCase);
        _queued.RemoveAll(set.Contains);
    }

    public void Clear() => _queued.Clear();
}