using System.Drawing;
using SixLabors.Fonts;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Rendering;

public class ImageSharpTextMeasurer(IFontProvider fontProvider) : ITextMeasurer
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

        var font = fontProvider.GetFont(fontSettings.FontFamily, fontSize);
        var measured = TextMeasurer.MeasureSize(text, new TextOptions(font));

        var padding = fontSettings.WordPadding * 2;
        var width = Math.Max(1, (int)Math.Ceiling(measured.Width) + padding);
        var height = Math.Max(1, (int)Math.Ceiling(measured.Height) + padding);

        return new Size(width, height);
    }
}
