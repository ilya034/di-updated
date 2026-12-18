using SixLabors.ImageSharp;

namespace TagsCloudContainer.Core.Rendering;

public class WebpImageEncoder : IImageEncoder
{
    public void Encode(Image image, Stream output) => image.SaveAsWebp(output);
}
