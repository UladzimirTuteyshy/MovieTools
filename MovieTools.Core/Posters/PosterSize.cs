namespace MovieTools.Core.Posters;

public record PosterSize(int Width, int Height)
{
    public int Width { get; } = SizeLimits.Require(Width, nameof(Width));
    public int Height { get; } = SizeLimits.Require(Height, nameof(Height));
}