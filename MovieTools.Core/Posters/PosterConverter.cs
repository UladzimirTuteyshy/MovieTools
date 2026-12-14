using System.Drawing;
using System.Drawing.Imaging;
using Encoder = System.Drawing.Imaging.Encoder;
using Image = System.Drawing.Image;
using Path = System.IO.Path;
using Rectangle = System.Drawing.Rectangle;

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
            else if (!IsReadable(file)) unreadable.Add(file.Name);
            else if (claimed.Add(target)) files.Add(file.Name);
            else taken.Add(file.Name);
        }

        return new ConvertScan(files, taken, unreadable);
    }

    public int Run() => Run(Scan());

    public int Run(ConvertScan scan)
    {
        if (scan.Files.Count == 0) return 0;

        var jpeg = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        using var parameters = new EncoderParameters(1);
        parameters.Param[0] = new EncoderParameter(Encoder.Quality, (long)PosterResizer.DefaultJpegQuality);

        var created = new List<string>();
        string current = "";
        try
        {
            foreach (var name in scan.Files)
            {
                current = name;
                string target = Path.Combine(folder, TargetOf(name));
                CreateJpeg(Path.Combine(folder, name), target, jpeg, parameters);
                created.Add(target);
            }
        }
        catch (Exception ex)
        {
            foreach (var path in created)
                File.Delete(path);

            throw new IOException($"{current}: {ex.Message}", ex);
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

    private static bool IsReadable(FileInfo file)
    {
        try
        {
            using var stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
            using var image = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: false);
            return image.Width > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static void CreateJpeg(string source, string target, ImageCodecInfo jpeg, EncoderParameters parameters)
    {
        using var stream = new MemoryStream(File.ReadAllBytes(source));
        using var image = Image.FromStream(stream);

        if (image.RawFormat.Guid == ImageFormat.Jpeg.Guid)
        {
            File.Copy(source, target);
            return;
        }

        var temp = target + ".tmp";
        try
        {
            using var flat = new Bitmap(image.Width, image.Height);
            flat.SetResolution(96, 96);

            using (var graphics = Graphics.FromImage(flat))
            {
                graphics.Clear(Color.White);
                graphics.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height),
                    0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
            }

            flat.Save(temp, jpeg, parameters);
            File.Move(temp, target);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }
    }
}