using Autofac.Features.Indexed;
using SixLabors.ImageSharp;
using TagsCloudContainer.Core.Common;

namespace TagsCloudContainer.Core.Rendering;

public class ImageSaver(IIndex<string, IImageEncoder> encoders) : IImageSaver
{
    public void Save(Image image, string filePath)
    {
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
