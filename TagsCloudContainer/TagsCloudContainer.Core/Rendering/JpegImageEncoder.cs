using SixLabors.ImageSharp;

namespace TagsCloudContainer.Core.Rendering;

public class JpegImageEncoder : IImageEncoder
{
    public void Encode(Image image, Stream output) => image.SaveAsJpeg(output);
}
