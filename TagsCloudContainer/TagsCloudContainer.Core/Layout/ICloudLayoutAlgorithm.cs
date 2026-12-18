using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Layout;

public interface ICloudLayoutAlgorithm
{
    ICloudLayouter CreateLayouter(CloudSettings settings);
}
