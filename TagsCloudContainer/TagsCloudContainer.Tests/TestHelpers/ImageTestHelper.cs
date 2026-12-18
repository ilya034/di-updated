using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TagsCloudContainer.Tests.TestHelpers;

internal static class ImageTestHelper
{
    public static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    public static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    public static readonly byte[] BmpSignature = [0x42, 0x4D];
    public static readonly byte[] WebpRiffPrefix = [0x52, 0x49, 0x46, 0x46];
    public static readonly byte[] WebpFormatTag = [0x57, 0x45, 0x42, 0x50];

    public static bool HasWebpSignature(byte[] bytes) =>
        bytes.Length >= 12
        && bytes.Take(4).SequenceEqual(WebpRiffPrefix)
        && bytes.Skip(8).Take(4).SequenceEqual(WebpFormatTag);

    public static bool HasNonBackgroundPixels(Image<Rgba32> image, Rgba32 background)
    {
        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                if (image[x, y] != background)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
