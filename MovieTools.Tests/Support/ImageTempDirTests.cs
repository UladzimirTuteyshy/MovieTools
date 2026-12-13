using System.Drawing;
using System.Drawing.Imaging;
using Image = System.Drawing.Image;

namespace MovieTools.Tests.Support;

public abstract class ImageTempDirTests : TempDirTests
{
    protected void MakeJpg(string name, int width, int height)
    {
        using var bitmap = new Bitmap(width, height);
        using (var graphics = Graphics.FromImage(bitmap))
            graphics.Clear(Color.SteelBlue);
        bitmap.Save(PathOf(name), ImageFormat.Jpeg);
    }

    protected (int Width, int Height) SizeOf(string name)
    {
        using var image = Image.FromFile(PathOf(name));
        return (image.Width, image.Height);
    }
}