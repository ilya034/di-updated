using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public interface ISpiralSettings
{
    Point Center { get; }

    double SpiralStep { get; }

    double AngleStep { get; }
}
