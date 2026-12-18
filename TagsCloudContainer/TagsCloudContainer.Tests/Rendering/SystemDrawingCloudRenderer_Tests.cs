using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class SystemDrawingCloudRenderer_Tests
{
    private readonly SystemFontProvider fontProvider = new();
    private SystemDrawingCloudRenderer renderer = null!;

    [SetUp]
    public void SetUp()
    {
        renderer = new SystemDrawingCloudRenderer(fontProvider);
    }

    [Test]
    public void Render_EmptyItems_ReturnsCanvasFilledWithBackgroundColor()
    {
        var background = Color.FromArgb(12, 34, 56);
        var settings = new ImageSettings
        {
            Width = 200,
            Height = 120,
            Margin = 10,
            BackgroundColor = background
        };

        using var image = renderer.Render([], settings, FontSettings.Default);

        image.Width.Should().Be(200);
        image.Height.Should().Be(120);
        image.GetPixel(0, 0).ToArgb().Should().Be(background.ToArgb());
        image.GetPixel(100, 60).ToArgb().Should().Be(background.ToArgb());
        image.GetPixel(199, 119).ToArgb().Should().Be(background.ToArgb());
    }

    [Test]
    public void Render_NonEmptyItems_DrawsPixelsDifferingFromBackground()
    {
        var background = Color.FromArgb(20, 20, 20);
        var settings = new ImageSettings
        {
            Width = 300,
            Height = 150,
            Margin = 10,
            BackgroundColor = background
        };
        var items = new[]
        {
            new TagLayoutItem(
                new WeightedWord("облако", 5),
                new Rectangle(-80, -30, 160, 60),
                36f,
                Color.FromArgb(255, 255, 255))
        };

        using var image = renderer.Render(items, settings, FontSettings.Default);

        image.Width.Should().Be(300);
        image.Height.Should().Be(150);
        ImageTestHelper.HasNonBackgroundPixels(image, background).Should().BeTrue();
    }

    [Test]
    public void Render_OversizedLayoutBounds_ScalesDownToFitCanvasWithoutThrowing()
    {
        var background = Color.FromArgb(10, 10, 10);
        var settings = new ImageSettings
        {
            Width = 240,
            Height = 120,
            Margin = 12,
            BackgroundColor = background
        };
        var items = new[]
        {
            new TagLayoutItem(
                new WeightedWord("massive", 10),
                new Rectangle(-2000, -1000, 4000, 2000),
                200f,
                Color.FromArgb(255, 100, 50))
        };

        using var image = renderer.Render(items, settings, FontSettings.Default);

        image.Width.Should().Be(240);
        image.Height.Should().Be(120);
        ImageTestHelper.HasNonBackgroundPixels(image, background).Should().BeTrue();
    }
}
