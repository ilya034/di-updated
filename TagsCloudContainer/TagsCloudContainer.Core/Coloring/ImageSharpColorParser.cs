using SixLabors.ImageSharp.PixelFormats;
using DrawingColor = System.Drawing.Color;
using ImageSharpColor = SixLabors.ImageSharp.Color;

namespace TagsCloudContainer.Core.Coloring;

public static class ImageSharpColorParser
{
    public static DrawingColor Parse(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (!ImageSharpColor.TryParse(value.Trim(), out var parsed))
        {
            throw new FormatException(
                $"Unsupported color format: '{value}'. Use HEX (#RGB, #RRGGBB, #RRGGBBAA) or a known color name.");
        }

        var rgba = parsed.ToPixel<Rgba32>();
        return DrawingColor.FromArgb(rgba.A, rgba.R, rgba.G, rgba.B);
    }
}
