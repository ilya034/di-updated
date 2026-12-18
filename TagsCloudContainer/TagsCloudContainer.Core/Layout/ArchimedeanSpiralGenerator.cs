using System.Drawing;

namespace TagsCloudContainer.Core.Layout;

public class ArchimedeanSpiralGenerator : ISpiralGenerator
{
    private readonly double spiralStep;
    private readonly double angleStep;

    public ArchimedeanSpiralGenerator(ArchimedeanSpiralSettings settings)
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

        Center = settings.Center;
        spiralStep = settings.SpiralStep;
        angleStep = settings.AngleStep;
    }

    public Point Center { get; }

    public IEnumerable<Point> GetPoints()
    {
        Point? previousPoint = null;
        var angle = 0.0;

        while (true)
        {
            var radius = spiralStep * angle;
            var x = Center.X + (int)Math.Round(radius * Math.Cos(angle));
            var y = Center.Y + (int)Math.Round(radius * Math.Sin(angle));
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
