namespace TagsCloudContainer.Core.Layout;

public interface ICloudLayoutAlgorithm
{
    ICloudLayouter CreateLayouter(ILayoutAlgorithmSettings settings);
}
