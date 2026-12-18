using System.Drawing;

namespace TagsCloudContainer.Core.Rendering;

public interface IFontProvider
{
    Font GetFont(string? fontFamily, float fontSize);
}
