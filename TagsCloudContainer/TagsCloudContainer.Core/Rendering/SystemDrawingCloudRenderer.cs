using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Core.Rendering;

public class SystemDrawingCloudRenderer(IFontProvider fontProvider) : ICloudRenderer
{
    public Bitmap Render(
        IReadOnlyList<TagLayoutItem> items,
        ImageSettings imageSettings,
        FontSettings fontSettings)
    {
        ValidateImageSettings(imageSettings);

        var bitmap = new Bitmap(imageSettings.Width, imageSettings.Height, PixelFormat.Format32bppArgb);

        try
        {
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            graphics.Clear(imageSettings.BackgroundColor);

            if (items.Count == 0)
            {
                return bitmap;
            }

            var boundingBox = CloudGeometry.GetBoundingBox(items.Select(item => item.Bounds).ToArray());
            var availableWidth = imageSettings.Width - 2 * imageSettings.Margin;
            var availableHeight = imageSettings.Height - 2 * imageSettings.Margin;

            var scaleX = (float)availableWidth / boundingBox.Width;
            var scaleY = (float)availableHeight / boundingBox.Height;
            var scale = Math.Min(1f, Math.Min(scaleX, scaleY));

            var offsetX = (imageSettings.Width - boundingBox.Width * scale) / 2f - boundingBox.Left * scale;
            var offsetY = (imageSettings.Height - boundingBox.Height * scale) / 2f - boundingBox.Top * scale;

            using var format = new StringFormat(StringFormat.GenericTypographic)
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            foreach (var item in items)
            {
                var scaledFontSize = Math.Max(1f, item.FontSize * scale);
                using var font = fontProvider.GetFont(fontSettings.FontFamily, scaledFontSize);
                using var brush = new SolidBrush(item.Color);

                var centerX = (item.Bounds.Left + item.Bounds.Width / 2f) * scale + offsetX;
                var centerY = (item.Bounds.Top + item.Bounds.Height / 2f) * scale + offsetY;

                graphics.DrawString(item.Word.Value, font, brush, centerX, centerY, format);
            }

            return bitmap;
        }
        catch
        {
            bitmap.Dispose();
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
}
