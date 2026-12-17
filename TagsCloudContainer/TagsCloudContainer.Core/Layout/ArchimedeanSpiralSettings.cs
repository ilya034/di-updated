using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public record ArchimedeanSpiralSettings : ISpiralSettings
{
    public static ArchimedeanSpiralSettings Default { get; } = new();

    public Point Center { get; init; } = Point.Empty;

    public double SpiralStep { get; init; } = 0.5;

    public double AngleStep { get; init; } = 0.05;
}
