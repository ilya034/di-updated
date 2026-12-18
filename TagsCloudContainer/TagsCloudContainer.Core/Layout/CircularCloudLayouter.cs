using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public class CircularCloudLayouter : ICloudLayouter
{
    private readonly List<Rectangle> rectangles = [];
    private readonly IEnumerator<Point> spiralPoints;

    public CircularCloudLayouter(ISpiralGenerator spiral, ArchimedeanSpiralSettings settings)
    {
        ArgumentNullException.ThrowIfNull(spiral);
        ArgumentNullException.ThrowIfNull(settings);

        Center = settings.Center;
        spiralPoints = spiral.GetPoints(settings).GetEnumerator();
    }

    public Point Center { get; }

    public IReadOnlyList<Rectangle> Rectangles => rectangles;

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rectangleSize),
                rectangleSize,
                "Rectangle width and height must be positive.");
        }

        var candidate = FindFirstFreeRectangleOnSpiral(rectangleSize);
        var tightened = ShiftTowardsCenter(candidate);
        rectangles.Add(tightened);
        return tightened;
    }

    private Rectangle FindFirstFreeRectangleOnSpiral(Size size)
    {
        while (spiralPoints.MoveNext())
        {
            var candidate = RectangleExtensions.FromCenter(spiralPoints.Current, size);
            if (!candidate.IntersectsWithAny(rectangles))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException(
            "Spiral generator stopped producing points before a free position was found.");
    }

    private Rectangle ShiftTowardsCenter(Rectangle rectangle)
    {
        var target = RectangleExtensions.FromCenter(Center, rectangle.Size).Location;

        while (true)
        {
            var dx = target.X - rectangle.X;
            var dy = target.Y - rectangle.Y;

            var stepX = Math.Sign(dx);
            var stepY = Math.Sign(dy);

            var moved = Math.Abs(dx) >= Math.Abs(dy)
                ? TryStep(ref rectangle, stepX, 0) | TryStep(ref rectangle, 0, stepY)
                : TryStep(ref rectangle, 0, stepY) | TryStep(ref rectangle, stepX, 0);

            if (!moved)
            {
                return rectangle;
            }
        }
    }

    private bool TryStep(ref Rectangle rectangle, int deltaX, int deltaY)
    {
        if (deltaX == 0 && deltaY == 0)
        {
            return false;
        }

        var shifted = new Rectangle(rectangle.X + deltaX, rectangle.Y + deltaY, rectangle.Width, rectangle.Height);
        if (shifted.IntersectsWithAny(rectangles))
        {
            return false;
        }

        rectangle = shifted;
        return true;
    }
}
