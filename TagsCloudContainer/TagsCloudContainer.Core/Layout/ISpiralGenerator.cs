using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public interface ISpiralGenerator
{
    IEnumerable<Point> GetPoints(ArchimedeanSpiralSettings settings);
}
