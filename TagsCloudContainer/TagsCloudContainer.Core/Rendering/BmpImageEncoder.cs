using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudContainer.Core.Rendering;

public class BmpImageEncoder : IImageEncoder
{
    public void Encode(Image image, Stream output) => image.Save(output, ImageFormat.Bmp);
}
