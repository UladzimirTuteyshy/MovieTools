using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace MovieTools.Core.Posters;

public record ResizeCandidate(string FileName, int Width, int Height)
{
    public string Describe(PosterSize target) =>
        $"{FileName}: {Width}×{Height} → {target.Width}×{target.Height}";
}

public record SizeScan(List<ResizeCandidate> Mismatched, List<string> Unreadable);

public class PosterResizer(string folder, PosterSizeCache? cache = null)
{
    public SizeScan Scan(PosterSize target)
    {
        var mismatched = new List<ResizeCandidate>();
        var unreadable = new List<string>();
        var seen = new List<(FileInfo File, int Width, int Height)>();

        foreach (var file in PosterDirectory.EnumerateJpgFiles(folder))
        {
            if (ReadSize(file) is not { } size)
            {
                unreadable.Add(file.Name);
                continue;
            }

            seen.Add((file, size.Width, size.Height));
            if (size.Width != target.Width || size.Height != target.Height)
                mismatched.Add(new ResizeCandidate(file.Name, size.Width, size.Height));
        }

        cache?.Commit(seen);

        return new SizeScan(
            [.. mismatched.OrderBy(c => c.FileName, StringComparer.Ordinal)],
            [.. unreadable.Order(StringComparer.Ordinal)]);
    }

    public int Resize(IReadOnlyCollection<ResizeCandidate> items, PosterSize target)
    {
        foreach (var item in items)
        {
            try
            {
                ResizeOne(Path.Combine(folder, item.FileName), target);
            }
            catch (Exception ex)
            {
                throw new IOException($"{item.FileName}: {ex.Message}", ex);
            }
        }

        return items.Count;
    }

    private (int Width, int Height)? ReadSize(FileInfo file) =>
        cache?.Find(file) ?? PosterImage.ReadSize(file);

    private static void ResizeOne(string path, PosterSize target)
    {
        using var stream = new MemoryStream(File.ReadAllBytes(path));
        using var source = Image.FromStream(stream);
        using var result = PosterImage.CreateCanvas(target.Width, target.Height);

        using (var graphics = Graphics.FromImage(result))
        using (var attributes = new ImageAttributes())
        {
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            attributes.SetWrapMode(WrapMode.TileFlipXY);

            graphics.DrawImage(source, new Rectangle(0, 0, target.Width, target.Height),
                0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        }

        PosterImage.SaveJpeg(result, path, overwrite: true);
    }
}