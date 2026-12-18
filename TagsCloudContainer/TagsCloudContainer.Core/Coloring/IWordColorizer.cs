using System.Drawing;

namespace TagsCloudContainer.Core.Coloring;

public interface IWordColorizer
{
    Color GetColor(ColoringContext context);
}
