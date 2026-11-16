namespace MovieTools.Core;

public record FileRename(string OldName, string NewName);

public record RenameBatch(List<FileRename> Renames);

public record PosterScan(List<PosterFile> Files, List<string> Unnumbered, List<int> DuplicateNumbers)
{
    public bool CanEdit => Unnumbered.Count == 0 && DuplicateNumbers.Count == 0;
    public int Count => Files.Count + Unnumbered.Count;
}

public class PosterFolder(string folder)
{
    private readonly string _folder = folder;

    public PosterScan Scan()
    {
        var files = new List<PosterFile>();
        var unnumbered = new List<string>();

        foreach (var path in Directory.EnumerateFiles(_folder))
        {
            var name = Path.GetFileName(path);
            if (!name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)) continue;

            if (PosterFile.TryParse(name, out var file)) files.Add(file!);
            else unnumbered.Add(name);
        }

        var duplicates = files.GroupBy(f => f.Number)
            .Where(g => g.Count() > 1).Select(g => g.Key).Order().ToList();

        return new PosterScan(
            [.. files.OrderBy(f => f.Number)],
            [.. unnumbered.Order(StringComparer.Ordinal)],
            duplicates);
    }

    /// <summary>Применить строки From | To. Бросает исключение, если правка недоступна.</summary>
    public RenameBatch Reorder(IEnumerable<PosterMove> moves)
    {
        var scan = Scan();
        if (!scan.CanEdit)
            throw new InvalidOperationException(
                "В папке есть файлы без номера или с повторяющимся номером. Сначала выполните нумерацию.");

        var plan = PosterReorderer.Plan(scan.Files, moves);
        return Apply(plan.Select(r => new FileRename(r.Old.FileName, r.New.FileName)));
    }

    /// <summary>Сплошная нумерация 0001.. : по номеру, затем по имени; файлы без номера в конце.</summary>
    /// <summary>Сплошная нумерация 0001.. : по номеру, затем по имени; файлы без номера в конце.</summary>
    public List<FileRename> PlanNormalize()
    {
        var scan = Scan();

        var all = scan.Files
            .OrderBy(f => f.Number).ThenBy(f => f.FileName, StringComparer.Ordinal)
            .Select(f => (Old: f.FileName, Tail: f.Rest))
            .Concat(scan.Unnumbered.Select(n => (Old: n, Tail: n)))
            .ToList();

        var renames = new List<FileRename>();
        for (int i = 0; i < all.Count; i++)
        {
            var newName = $"{i + 1:D4}-{all[i].Tail}";
            if (!newName.Equals(all[i].Old, StringComparison.Ordinal))
                renames.Add(new FileRename(all[i].Old, newName));
        }
        return renames;
    }

    public RenameBatch Apply(IEnumerable<FileRename> renames)
    {
        var list = renames.ToList();

        // заранее проверяем все целевые имена, чтобы не начинать, если что-то занято
        foreach (var r in list)
            if (File.Exists(Path.Combine(_folder, r.NewName)))
                throw new IOException($"Файл {r.NewName} уже существует. Ничего не изменено.");

        var done = new List<FileRename>();
        try
        {
            foreach (var r in list)
            {
                File.Move(Path.Combine(_folder, r.OldName), Path.Combine(_folder, r.NewName));
                done.Add(r);
            }
        }
        catch
        {
            Rollback(done); // сбой посередине: возвращаем уже переименованное
            throw;
        }

        return new RenameBatch(done);
    }

    public void Undo(RenameBatch batch)
    {
        foreach (var r in batch.Renames)
        {
            if (!File.Exists(Path.Combine(_folder, r.NewName)) ||
                File.Exists(Path.Combine(_folder, r.OldName)))
                throw new InvalidOperationException(
                    "Папка изменилась после операции, отмена невозможна.");
        }
        Rollback(batch.Renames);
    }

    private void Rollback(IEnumerable<FileRename> done)
    {
        foreach (var r in done.Reverse())
            File.Move(Path.Combine(_folder, r.NewName), Path.Combine(_folder, r.OldName));
    }
}