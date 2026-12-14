using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Encoder = System.Drawing.Imaging.Encoder;
using Image = System.Drawing.Image;
using Path = System.IO.Path;
using Rectangle = System.Drawing.Rectangle;

namespace MovieTools.Core.Posters;

public class PosterResizer(string folder, PosterSizeCache? cache = null)
{
    public const int DefaultJpegQuality = 95;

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

    public int Resize(IReadOnlyCollection<ResizeCandidate> items, PosterSize target, int quality = DefaultJpegQuality)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quality, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(quality, 100);

        var jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var parameters = new EncoderParameters(1);
        parameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);

        foreach (var item in items)
        {
            try
            {
                ResizeOne(Path.Combine(folder, item.FileName), target, jpeg, parameters);
            }
            catch (Exception ex)
            {
                throw new IOException($"{item.FileName}: {ex.Message}", ex);
            }
        }

        return items.Count;
    }

    private (int Width, int Height)? ReadSize(FileInfo file)
    {
        if (cache?.Find(file) is { } cached) return cached;

        try
        {
            using var stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);
            return (image.Width, image.Height);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static void ResizeOne(string path, PosterSize target, ImageCodecInfo jpeg, EncoderParameters parameters)
    {
        var temp = path + ".tmp";
        try
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using var source = Image.FromStream(stream);
            using var result = new Bitmap(target.Width, target.Height);
            result.SetResolution(96, 96);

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

            result.Save(temp, jpeg, parameters);
            File.Move(temp, path, overwrite: true);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }
    }
}