using SixLabors.ImageSharp;

namespace TagsCloudContainer.Core.Rendering;

public class PngImageEncoder : IImageEncoder
{
    public void Encode(Image image, Stream output) => image.SaveAsPng(output);
}
