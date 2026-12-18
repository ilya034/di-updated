using System.Drawing;

namespace TagsCloudContainer.Core.Rendering;

public interface IImageSaver
{
    void Save(Image image, string filePath);
}
