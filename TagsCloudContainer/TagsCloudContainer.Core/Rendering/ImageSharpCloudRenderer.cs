using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Layout;
using DrawingColor = System.Drawing.Color;
using ImageSharpColor = SixLabors.ImageSharp.Color;
using ImageSharpPointF = SixLabors.ImageSharp.PointF;

namespace TagsCloudContainer.Core.Rendering;

public class ImageSharpCloudRenderer(IFontProvider fontProvider) : ICloudRenderer
{
    public Image<Rgba32> Render(
        IReadOnlyList<TagLayoutItem> items,
        ImageSettings imageSettings,
        FontSettings fontSettings)
    {
        ValidateImageSettings(imageSettings);

        var image = new Image<Rgba32>(imageSettings.Width, imageSettings.Height);

        try
        {
            var background = ToImageSharpColor(imageSettings.BackgroundColor);
            image.Mutate(ctx => ctx.Fill(background));

            if (items.Count == 0)
            {
                return image;
            }

            var boundingBox = CloudGeometry.GetBoundingBox(items.Select(item => item.Bounds).ToArray());
            var availableWidth = imageSettings.Width - 2 * imageSettings.Margin;
            var availableHeight = imageSettings.Height - 2 * imageSettings.Margin;

            var scaleX = (float)availableWidth / boundingBox.Width;
            var scaleY = (float)availableHeight / boundingBox.Height;
            var scale = Math.Min(1f, Math.Min(scaleX, scaleY));

            var offsetX = (imageSettings.Width - boundingBox.Width * scale) / 2f - boundingBox.Left * scale;
            var offsetY = (imageSettings.Height - boundingBox.Height * scale) / 2f - boundingBox.Top * scale;

            image.Mutate(ctx =>
            {
                foreach (var item in items)
                {
                    var scaledFontSize = Math.Max(1f, item.FontSize * scale);
                    var font = fontProvider.GetFont(fontSettings.FontFamily, scaledFontSize);

                    var centerX = (item.Bounds.Left + item.Bounds.Width / 2f) * scale + offsetX;
                    var centerY = (item.Bounds.Top + item.Bounds.Height / 2f) * scale + offsetY;

                    var textOptions = new RichTextOptions(font)
                    {
                        Origin = new ImageSharpPointF(centerX, centerY),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    ctx.DrawText(textOptions, item.Word.Value, ToImageSharpColor(item.Color));
                }
            });

            return image;
        }
        catch
        {
            image.Dispose();
            throw;
        }
    }

    private static void ValidateImageSettings(ImageSettings imageSettings)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(imageSettings.Width, nameof(imageSettings.Width));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(imageSettings.Height, nameof(imageSettings.Height));
        ArgumentOutOfRangeException.ThrowIfNegative(imageSettings.Margin, nameof(imageSettings.Margin));

        if (imageSettings.Margin * 2 >= Math.Min(imageSettings.Width, imageSettings.Height))
        {
            throw new ArgumentOutOfRangeException(
                nameof(imageSettings),
                imageSettings.Margin,
                "Image margin must be less than half of both image width and height.");
        }
    }

    private static ImageSharpColor ToImageSharpColor(DrawingColor color)
    {
        return ImageSharpColor.FromRgba(color.R, color.G, color.B, color.A);
    }
}
