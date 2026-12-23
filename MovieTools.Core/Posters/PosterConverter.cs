using System.Drawing;
using System.Drawing.Imaging;
using MovieTools.Core.Files;

namespace MovieTools.Core.Posters;

public record ConvertScan(List<string> Files, List<string> NameTaken, List<string> Unreadable);

public class PosterConverter(string folder)
{
    private const string TargetExtension = ".jpg";

    public ConvertScan Scan()
    {
        var files = new List<string>();
        var taken = new List<string>();
        var unreadable = new List<string>();
        var claimed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in PosterDirectory.EnumerateConvertibleFiles(folder)
                     .OrderBy(candidate => candidate.Name, StringComparer.Ordinal))
        {
            string target = TargetOf(file.Name);

            if (File.Exists(Path.Combine(folder, target))) taken.Add(file.Name);
            else if (PosterImage.ReadSize(file) is null) unreadable.Add(file.Name);
            else if (claimed.Add(target)) files.Add(file.Name);
            else taken.Add(file.Name);
        }

        return new ConvertScan(files, taken, unreadable);
    }

    public int Run(ConvertScan scan)
    {
        if (scan.Files.Count == 0) return 0;

        var created = new List<string>();
        string current = "";
        try
        {
            foreach (var name in scan.Files)
            {
                current = name;
                string target = Path.Combine(folder, TargetOf(name));
                CreateJpeg(Path.Combine(folder, name), target);
                created.Add(target);
            }
        }
        catch (Exception ex)
        {
            var left = Rollback.Run(created, File.Delete);
            var failure = new IOException($"{current}: {ex.Message}", ex);
            if (left.Count == 0) throw failure;

            throw Rollback.Failure(failure, left.Select(path => Path.GetFileName(path)));
        }

        var stuck = new List<string>();
        foreach (var name in scan.Files)
        {
            try
            {
                File.Delete(Path.Combine(folder, name));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                stuck.Add(name);
            }
        }

        if (stuck.Count > 0)
            throw new IOException($"Converted, but these files could not be removed: {string.Join(", ", stuck)}");

        return scan.Files.Count;
    }

    private static string TargetOf(string name) => Path.GetFileNameWithoutExtension(name) + TargetExtension;

    private static void CreateJpeg(string source, string target)
    {
        using var stream = new MemoryStream(File.ReadAllBytes(source));
        using var image = Image.FromStream(stream);

        if (image.RawFormat.Guid == ImageFormat.Jpeg.Guid)
        {
            File.Copy(source, target);
            return;
        }

        using var flat = PosterImage.CreateCanvas(image.Width, image.Height);
        using (var graphics = Graphics.FromImage(flat))
        {
            graphics.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height),
                0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
        }

        PosterImage.SaveJpeg(flat, target, overwrite: false);
    }
}