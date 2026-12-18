using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public class ArchimedeanSpiralGenerator : ISpiralGenerator
{
    public IEnumerable<Point> GetPoints(ArchimedeanSpiralSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (!double.IsFinite(settings.SpiralStep) || settings.SpiralStep <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings),
                settings.SpiralStep,
                "Spiral step must be a positive finite number.");
        }

        if (!double.IsFinite(settings.AngleStep) || settings.AngleStep <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings),
                settings.AngleStep,
                "Angle step must be a positive finite number.");
        }

        return GeneratePoints(settings.Center, settings.SpiralStep, settings.AngleStep);
    }

    private static IEnumerable<Point> GeneratePoints(Point center, double spiralStep, double angleStep)
    {
        Point? previousPoint = null;
        var angle = 0.0;

        while (true)
        {
            var radius = spiralStep * angle;
            var x = center.X + (int)Math.Round(radius * Math.Cos(angle));
            var y = center.Y + (int)Math.Round(radius * Math.Sin(angle));
            var currentPoint = new Point(x, y);

            if (currentPoint != previousPoint)
            {
                yield return currentPoint;
                previousPoint = currentPoint;
            }

            angle += angleStep;
        }
    }
}
