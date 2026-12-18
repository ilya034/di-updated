using System.Drawing;

namespace TagsCloudContainer.Tests.TestHelpers;

internal static class GeometryTestHelper
{
    public static bool HasAnyIntersection(IReadOnlyList<Rectangle> rectangles)
    {
        for (var i = 0; i < rectangles.Count; i++)
        {
            for (var j = i + 1; j < rectangles.Count; j++)
            {
                if (rectangles[i].IntersectsWith(rectangles[j]))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
