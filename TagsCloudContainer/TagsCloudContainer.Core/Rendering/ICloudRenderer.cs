using System.Drawing;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Rendering;

public interface ICloudRenderer
{
    Bitmap Render(IReadOnlyList<TagLayoutItem> items, ImageSettings imageSettings, FontSettings fontSettings);
}
