using SixLabors.Fonts;

namespace TagsCloudContainer.Core.Rendering;

public interface IFontProvider
{
    Font GetFont(string? fontFamily, float fontSize);
}
