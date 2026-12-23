using MovieTools.Core.Collections;
using MovieTools.Core.Files;

namespace MovieTools.Core.Unsorted;

internal sealed class UnsortedDraft(UnsortedRequest request)
{
    public UnsortedRequest Request { get; } = request;
    public string Id { get; set; } = request.Id;
    public NamedFile? Parsed { get; set; }
    public string NewName { get; set; } = "";
    public int? PosterNumber { get; set; }
    public string? Problem { get; private set; }

    public bool IsOk => Problem is null;

    public void Fail(string problem) => Problem ??= problem;

    public CollectionMove MoveTo(CollectionSource source) =>
        new(source, new FileMove(Request.FullPath, Path.Combine(source.Folder, NewName)));

    public UnsortedItem ToItem() => new(Request, IsOk ? NewName : "", IsOk ? PosterNumber : null, Problem);
}