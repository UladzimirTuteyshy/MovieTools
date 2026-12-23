namespace MovieTools.Core.Posters;

public enum Placement { Before, After }

public record PosterPlacement(int Poster, Placement Place, int Anchor);