using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public interface ISpiralGenerator
{
    Point Center { get; }

    IEnumerable<Point> GetPoints();
}
