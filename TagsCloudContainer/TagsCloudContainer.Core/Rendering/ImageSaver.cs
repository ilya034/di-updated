using System.Drawing;
using Autofac.Features.Indexed;
using TagsCloudContainer.Core.Common;

namespace TagsCloudContainer.Core.Rendering;

public class ImageSaver(IIndex<string, IImageEncoder> encoders) : IImageSaver
{
    public void Save(Image image, string filePath)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var encoder = encoders.GetByFileExtension(filePath, "output image format");

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var stream = File.Create(filePath);
        encoder.Encode(image, stream);
    }
}
