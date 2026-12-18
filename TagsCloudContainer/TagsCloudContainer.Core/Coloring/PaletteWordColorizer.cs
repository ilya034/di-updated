using System.Drawing;

namespace TagsCloudContainer.Core.Coloring;

public class PaletteWordColorizer : IWordColorizer
{
    public Color GetColor(ColoringContext context)
    {
        if (context.Palette.Count == 0)
        {
            throw new ArgumentException("Color palette must contain at least one color.", nameof(context));
        }

        return context.Palette[context.Index % context.Palette.Count];
    }
}
