namespace MovieTools.Core;

/// <summary>Постер: номер из имени файла и остаток имени (id + расширение).</summary>
public record PosterFile(int Number, string Rest)
{
    public string FileName => $"{Number:D4}-{Rest}";

    public static bool TryParse(string fileName, out PosterFile? file)
    {
        file = null;
        int dash = fileName.IndexOf('-');
        if (dash != 4 || fileName.Length == 5) return false;

        var prefix = fileName.AsSpan(0, dash);
        foreach (var c in prefix)
            if (!char.IsAsciiDigit(c)) return false;

        if (!int.TryParse(prefix, out int number) || number < 1) return false;

        file = new PosterFile(number, fileName[(dash + 1)..]);
        return true;
    }
}

public record PosterMove(int From, int To);

public record PosterRename(PosterFile Old, PosterFile New);