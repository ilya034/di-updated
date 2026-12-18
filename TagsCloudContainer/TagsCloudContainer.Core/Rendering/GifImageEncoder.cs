using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudContainer.Core.Rendering;

public class GifImageEncoder : IImageEncoder
{
    public void Encode(Image image, Stream output) => image.Save(output, ImageFormat.Gif);
}
