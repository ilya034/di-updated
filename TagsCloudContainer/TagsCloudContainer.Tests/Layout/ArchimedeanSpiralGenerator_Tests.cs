using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Tests.Layout;

[TestFixture]
public class ArchimedeanSpiralGenerator_Tests
{
    private readonly ArchimedeanSpiralGenerator spiral = new();

    private static readonly double[] InvalidPositiveSteps =
    [
        0,
        -0.5,
        double.NaN,
        double.PositiveInfinity,
        double.NegativeInfinity
    ];

    [TestCaseSource(nameof(InvalidPositiveSteps))]
    public void GetPoints_InvalidSpiralStep_ThrowsArgumentOutOfRangeException(double invalidSpiralStep)
    {
        var settings = ArchimedeanSpiralSettings.Default with { SpiralStep = invalidSpiralStep };

        AssertInvalidSettingsThrows(settings, invalidSpiralStep);
    }

    [TestCaseSource(nameof(InvalidPositiveSteps))]
    public void GetPoints_InvalidAngleStep_ThrowsArgumentOutOfRangeException(double invalidAngleStep)
    {
        var settings = ArchimedeanSpiralSettings.Default with { AngleStep = invalidAngleStep };

        AssertInvalidSettingsThrows(settings, invalidAngleStep);
    }

    private void AssertInvalidSettingsThrows(ArchimedeanSpiralSettings settings, double invalidValue)
    {
        var act = () => spiral.GetPoints(settings);

        act.Should().Throw<ArgumentOutOfRangeException>()
            .Where(ex => Equals(ex.ActualValue, invalidValue)
                         && ex.Message.Contains(invalidValue.ToString()));
    }

    [TestCase(0, 0)]
    [TestCase(100, -50)]
    public void GetPoints_FirstPoint_ReturnsCenter(int centerX, int centerY)
    {
        var center = new Point(centerX, centerY);

        var firstPoint = spiral.GetPoints(new ArchimedeanSpiralSettings { Center = center }).First();

        firstPoint.Should().Be(center);
    }

    [Test]
    public void GetPoints_ConsecutivePoints_DoesNotRepeat()
    {
        var points = spiral.GetPoints(ArchimedeanSpiralSettings.Default).Take(200).ToList();

        for (var i = 1; i < points.Count; i++)
        {
            points[i].Should().NotBe(points[i - 1]);
        }
    }

    [Test]
    public void GetPoints_MultipleTurns_VisitsAllQuadrantsAroundCenter()
    {
        var center = new Point(50, -30);

        var points = spiral.GetPoints(new ArchimedeanSpiralSettings { Center = center }).Take(500).ToList();

        points.Should().Contain(p => p.X > center.X && p.Y > center.Y);
        points.Should().Contain(p => p.X < center.X && p.Y > center.Y);
        points.Should().Contain(p => p.X < center.X && p.Y < center.Y);
        points.Should().Contain(p => p.X > center.X && p.Y < center.Y);
    }

    [Test]
    public void GetPoints_MultiplePoints_ExpandsFromCenter()
    {
        var center = new Point(0, 0);
        var maxRoundingError = Math.Sqrt(2);

        var points = spiral.GetPoints(new ArchimedeanSpiralSettings { Center = center }).Take(1000).ToList();

        var maxDistance = 0.0;
        foreach (var point in points)
        {
            var distance = CloudGeometry.Distance(point, center);
            distance.Should().BeGreaterOrEqualTo(maxDistance - maxRoundingError);
            maxDistance = Math.Max(maxDistance, distance);
        }

        maxDistance.Should().BeGreaterThan(0);
    }
}
