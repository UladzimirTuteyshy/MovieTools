using System.Drawing;
using System.Drawing.Imaging;

namespace MovieTools.Tests.Support;

public abstract class ImageTempDirTests : TempDirTests
{
    protected void MakeImage(string name, ImageFormat format, Color color, int width = 20, int height = 30)
    {
        using var bitmap = new Bitmap(width, height);
        using (var graphics = Graphics.FromImage(bitmap))
            graphics.Clear(color);
        bitmap.Save(PathOf(name), format);
    }

    protected void MakeJpg(string name, int width, int height) =>
        MakeImage(name, ImageFormat.Jpeg, Color.SteelBlue, width, height);

    protected (int Width, int Height) SizeOf(string name)
    {
        using var image = Image.FromFile(PathOf(name));
        return (image.Width, image.Height);
    }
}