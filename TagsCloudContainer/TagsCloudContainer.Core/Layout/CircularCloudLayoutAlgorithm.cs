using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Layout;

public class CircularCloudLayoutAlgorithm(ISpiralGenerator spiralGenerator) : ICloudLayoutAlgorithm
{
    public ICloudLayouter CreateLayouter(CloudSettings settings) =>
        new CircularCloudLayouter(spiralGenerator, settings.Spiral);
}
