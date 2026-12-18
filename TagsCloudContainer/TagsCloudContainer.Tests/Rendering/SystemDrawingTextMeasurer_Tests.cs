using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class SystemDrawingTextMeasurer_Tests
{
    private readonly SystemDrawingTextMeasurer measurer = new(new SystemFontProvider());

    [Test]
    public void Measure_NonEmptyWord_ReturnsPositiveDimensions()
    {
        var size = measurer.Measure("cloud", FontSettings.Default, 24f);

        size.Width.Should().BeGreaterThan(0);
        size.Height.Should().BeGreaterThan(0);
    }

    [Test]
    public void Measure_LargerFontSize_ProducesLargerDimensions()
    {
        var small = measurer.Measure("architecture", FontSettings.Default, 14f);
        var large = measurer.Measure("architecture", FontSettings.Default, 48f);

        large.Width.Should().BeGreaterThan(small.Width);
        large.Height.Should().BeGreaterThan(small.Height);
    }

    [Test]
    public void Measure_LongerWord_ProducesGreaterWidth()
    {
        var shortWord = measurer.Measure("tag", FontSettings.Default, 24f);
        var longWord = measurer.Measure("tagscloudcontainer", FontSettings.Default, 24f);

        longWord.Width.Should().BeGreaterThan(shortWord.Width);
    }

    [Test]
    public void Measure_NegativePadding_ThrowsArgumentOutOfRangeException()
    {
        var settings = FontSettings.Default with { WordPadding = -1 };

        var act = () => measurer.Measure("cloud", settings, 20f);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
