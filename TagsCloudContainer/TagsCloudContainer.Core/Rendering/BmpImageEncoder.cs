using SixLabors.ImageSharp;

namespace TagsCloudContainer.Core.Rendering;

public class BmpImageEncoder : IImageEncoder
{
    public void Encode(Image image, Stream output) => image.SaveAsBmp(output);
}
