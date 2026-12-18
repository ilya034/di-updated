namespace TagsCloudContainer.Core.Layout;

public class CircularCloudLayoutAlgorithm(
    Func<ArchimedeanSpiralSettings, ISpiralGenerator> spiralFactory)
    : CloudLayoutAlgorithm<CircularLayoutSettings>
{
    protected override ICloudLayouter CreateLayouter(CircularLayoutSettings settings) =>
        new CircularCloudLayouter(spiralFactory(settings.Spiral));
}
