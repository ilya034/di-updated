using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Tests.Layout;

[TestFixture]
public class CircularCloudLayoutAlgorithm_Tests
{
    private CircularCloudLayoutAlgorithm algorithm = null!;

    [SetUp]
    public void SetUp()
    {
        algorithm = new CircularCloudLayoutAlgorithm(settings => new ArchimedeanSpiralGenerator(settings));
    }

    [Test]
    public void CreateLayouter_CalledTwice_ReturnsFreshIndependentInstances()
    {
        var first = algorithm.CreateLayouter(CircularLayoutSettings.Default);
        var second = algorithm.CreateLayouter(CircularLayoutSettings.Default);

        first.PutNextRectangle(new Size(40, 20));

        first.Should().NotBeSameAs(second);
        first.Rectangles.Should().HaveCount(1);
        second.Rectangles.Should().BeEmpty();
    }

    [Test]
    public void CreateLayouter_WithCustomSpiralSettings_AppliesSettingsToCreatedLayouter()
    {
        var firstSettings = new CircularLayoutSettings
        {
            Spiral = new ArchimedeanSpiralSettings { Center = new Point(10, 20), SpiralStep = 0.5, AngleStep = 0.05 }
        };
        var secondSettings = new CircularLayoutSettings
        {
            Spiral = new ArchimedeanSpiralSettings { Center = new Point(-30, 50), SpiralStep = 2.0, AngleStep = 0.2 }
        };

        var first = algorithm.CreateLayouter(firstSettings);
        var second = algorithm.CreateLayouter(secondSettings);

        first.Center.Should().Be(new Point(10, 20));
        second.Center.Should().Be(new Point(-30, 50));
    }
}
