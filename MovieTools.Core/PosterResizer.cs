using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Encoder = System.Drawing.Imaging.Encoder;
using Image = System.Drawing.Image;
using Path = System.IO.Path;
using Rectangle = System.Drawing.Rectangle;

namespace MovieTools.Core;


public record PosterSize(int Width, int Height);

public record ResizeCandidate(string FileName, int Width, int Height)
{
    public string Describe(PosterSize target) =>
        $"{FileName}: {Width}×{Height} → {target.Width}×{target.Height}";
}

public record SizeScan(List<ResizeCandidate> Mismatched, List<string> Unreadable);

public class PosterResizer(string folder)
{
    private readonly string _folder = folder;

    public const int DefaultJpegQuality = 95;

    /// <summary>Находит jpg, размер которых не совпадает с целевым. Читает только заголовки.</summary>
    public SizeScan Scan(PosterSize target)
    {
        CheckSize(target);

        var mismatched = new List<ResizeCandidate>();
        var unreadable = new List<string>();

        foreach (var path in Directory.EnumerateFiles(_folder))
        {
            var name = Path.GetFileName(path);
            if (!name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)) continue;

            try
            {
                // FileShare.Delete: файл можно переименовать, пока читается его заголовок
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);
                // validateImageData: false: читается только заголовок, картинка не декодируется
                using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);

                if (image.Width != target.Width || image.Height != target.Height)
                    mismatched.Add(new ResizeCandidate(name, image.Width, image.Height));
            }
            catch (Exception)
            {
                unreadable.Add(name); // один битый файл не должен ронять проверку всей папки
            }
        }

        return new SizeScan(
            [.. mismatched.OrderBy(c => c.FileName, StringComparer.Ordinal)],
            [.. unreadable.Order(StringComparer.Ordinal)]);
    }

    /// <summary>Приводит файлы к целевому размеру (растяжение без кадрирования). Возвращает, сколько изменено.</summary>
    public int Resize(IEnumerable<ResizeCandidate> items, PosterSize target, int quality = DefaultJpegQuality)
    {
        CheckSize(target);
        if (quality is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(quality), "Quality must be between 1 and 100.");

        var jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var parameters = new EncoderParameters(1);
        parameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)quality);

        int done = 0;
        foreach (var item in items)
        {
            try
            {
                ResizeOne(Path.Combine(_folder, item.FileName), target, jpeg, parameters);
            }
            catch (Exception ex)
            {
                throw new IOException($"{item.FileName}: {ex.Message}", ex);
            }
            done++;
        }
        return done;
    }

    private static void ResizeOne(string path, PosterSize target, ImageCodecInfo jpeg, EncoderParameters parameters)
    {
        var tmp = path + ".tmp";
        try
        {
            // файл читается в память, чтобы исходник не оставался заблокированным
            using var ms = new MemoryStream(File.ReadAllBytes(path));
            using var source = Image.FromStream(ms);
            using var result = new Bitmap(target.Width, target.Height);
            result.SetResolution(96, 96);

            using (var g = Graphics.FromImage(result))
            using (var attrs = new ImageAttributes())
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.SmoothingMode = SmoothingMode.HighQuality;
                attrs.SetWrapMode(WrapMode.TileFlipXY); // без светлой каймы по краям

                g.DrawImage(source, new Rectangle(0, 0, target.Width, target.Height),
                    0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attrs);
            }

            result.Save(tmp, jpeg, parameters);
            File.Move(tmp, path, overwrite: true); // заменяем исходник готовым файлом
        }
        catch
        {
            if (File.Exists(tmp)) File.Delete(tmp);
            throw;
        }
    }

    private static void CheckSize(PosterSize target)
    {
        if (!SizeLimits.IsValid(target.Width) || !SizeLimits.IsValid(target.Height))
            throw new ArgumentOutOfRangeException(nameof(target),
                $"Size must be between {SizeLimits.Min} and {SizeLimits.Max} pixels.");
    }
}