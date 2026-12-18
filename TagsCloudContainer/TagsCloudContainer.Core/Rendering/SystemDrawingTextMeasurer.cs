using System.Drawing;
using System.Drawing.Text;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Rendering;

public class SystemDrawingTextMeasurer(IFontProvider fontProvider) : ITextMeasurer
{
    public Size Measure(string text, FontSettings fontSettings, float fontSize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        if (fontSettings.WordPadding < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fontSettings),
                fontSettings.WordPadding,
                "Word padding cannot be negative.");
        }

        using var font = fontProvider.GetFont(fontSettings.FontFamily, fontSize);
        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        using var format = new StringFormat(StringFormat.GenericTypographic);
        var measured = graphics.MeasureString(text, font, PointF.Empty, format);

        var padding = fontSettings.WordPadding * 2;
        var width = Math.Max(1, (int)Math.Ceiling(measured.Width) + padding);
        var height = Math.Max(1, (int)Math.Ceiling(measured.Height) + padding);

        return new Size(width, height);
    }
}
