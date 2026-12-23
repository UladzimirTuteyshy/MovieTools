using System.Drawing;
using System.Drawing.Imaging;
using MovieTools.Core.Files;

namespace MovieTools.Core.Posters;

internal static class PosterImage
{
    private const long JpegQuality = 95;
    private const float Dpi = 96;

    private static readonly ImageCodecInfo Jpeg =
        ImageCodecInfo.GetImageEncoders().First(codec => codec.FormatID == ImageFormat.Jpeg.Guid);

    /// <summary>Pixel size of the image, or null when the file cannot be read as one.</summary>
    public static (int Width, int Height)? ReadSize(FileInfo file)
    {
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

    public static Bitmap CreateCanvas(int width, int height)
    {
        var canvas = new Bitmap(width, height);
        canvas.SetResolution(Dpi, Dpi);

        using var graphics = Graphics.FromImage(canvas);
        graphics.Clear(Color.White);
        return canvas;
    }

    public static void SaveJpeg(Image image, string path, bool overwrite)
    {
        using var parameters = new EncoderParameters(1);
        parameters.Param[0] = new EncoderParameter(Encoder.Quality, JpegQuality);

        if (overwrite)
            AtomicFile.Write(path, Save);
        else
            AtomicFile.Create(path, Save);

        void Save(string temp) => image.Save(temp, Jpeg, parameters);
    }
}