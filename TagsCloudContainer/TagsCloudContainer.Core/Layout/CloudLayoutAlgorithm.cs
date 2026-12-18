namespace TagsCloudContainer.Core.Layout;

public abstract class CloudLayoutAlgorithm<TSettings> : ICloudLayoutAlgorithm
    where TSettings : ILayoutAlgorithmSettings
{
    public ICloudLayouter CreateLayouter(ILayoutAlgorithmSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return CreateLayouter((TSettings)settings);
    }

    protected abstract ICloudLayouter CreateLayouter(TSettings settings);
}
