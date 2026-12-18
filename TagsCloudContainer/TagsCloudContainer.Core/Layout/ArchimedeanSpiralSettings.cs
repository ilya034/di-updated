using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public record ArchimedeanSpiralSettings
{
    public const double DefaultSpiralStep = 0.5;
    public const double DefaultAngleStep = 0.05;

    public static ArchimedeanSpiralSettings Default { get; } = new();

    public Point Center { get; init; } = Point.Empty;

    public double SpiralStep { get; init; } = DefaultSpiralStep;

    public double AngleStep { get; init; } = DefaultAngleStep;
}
