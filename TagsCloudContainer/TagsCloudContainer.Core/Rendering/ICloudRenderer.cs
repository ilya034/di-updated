using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Rendering;

public interface ICloudRenderer
{
    Image<Rgba32> Render(IReadOnlyList<TagLayoutItem> items, ImageSettings imageSettings, FontSettings fontSettings);
}
