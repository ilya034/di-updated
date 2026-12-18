using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudContainer.Tests.TestHelpers;

internal static class ImageTestHelper
{
    public static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    public static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    public static readonly byte[] BmpSignature = [0x42, 0x4D];
    public static readonly byte[] GifSignature = [0x47, 0x49, 0x46, 0x38];

    public static Bitmap CreateSolidBitmap(int width, int height, Color color)
    {
        var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(color);
        return bitmap;
    }

    public static bool HasNonBackgroundPixels(Bitmap image, Color background)
    {
        var backgroundArgb = background.ToArgb();
        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                if (image.GetPixel(x, y).ToArgb() != backgroundArgb)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
