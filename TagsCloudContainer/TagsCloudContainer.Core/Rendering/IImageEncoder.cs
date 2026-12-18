using SixLabors.ImageSharp;

namespace TagsCloudContainer.Core.Rendering;

public interface IImageEncoder
{
    void Encode(Image image, Stream output);
}
