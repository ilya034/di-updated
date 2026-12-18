using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Layout;

public class CircularCloudLayoutAlgorithm(
    Func<ArchimedeanSpiralSettings, ISpiralGenerator> spiralFactory) : ICloudLayoutAlgorithm
{
    public ICloudLayouter CreateLayouter(CloudSettings settings) =>
        new CircularCloudLayouter(spiralFactory(settings.Spiral));
}
