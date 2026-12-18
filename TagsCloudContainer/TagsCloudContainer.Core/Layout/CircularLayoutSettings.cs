namespace TagsCloudContainer.Core.Layout;

public record CircularLayoutSettings : ILayoutAlgorithmSettings
{
    public static CircularLayoutSettings Default { get; } = new();

    public ArchimedeanSpiralSettings Spiral { get; init; } = ArchimedeanSpiralSettings.Default;
}
