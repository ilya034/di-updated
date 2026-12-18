using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace TagsCloudContainer.Tests.TestHelpers;

internal static class ImageTestHelper
{
    public static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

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
