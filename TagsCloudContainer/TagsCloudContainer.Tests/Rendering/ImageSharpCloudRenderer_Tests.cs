using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class ImageSharpCloudRenderer_Tests
{
    private readonly SystemFontProvider fontProvider = new();
    private ImageSharpCloudRenderer renderer = null!;

    [SetUp]
    public void SetUp()
    {
        renderer = new ImageSharpCloudRenderer(fontProvider);
    }

    [Test]
    public void Render_EmptyItems_ReturnsCanvasFilledWithBackgroundColor()
    {
        var settings = new ImageSettings
        {
            Width = 200,
            Height = 120,
            Margin = 10,
            BackgroundColor = Color.FromArgb(12, 34, 56)
        };

        using var image = renderer.Render([], settings, FontSettings.Default);

        image.Width.Should().Be(200);
        image.Height.Should().Be(120);
        var expected = new Rgba32(12, 34, 56, 255);
        image[0, 0].Should().Be(expected);
        image[100, 60].Should().Be(expected);
        image[199, 119].Should().Be(expected);
    }

    [Test]
    public void Render_NonEmptyItems_DrawsPixelsDifferingFromBackground()
    {
        var settings = new ImageSettings
        {
            Width = 300,
            Height = 150,
            Margin = 10,
            BackgroundColor = Color.FromArgb(20, 20, 20)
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
        CountNonBackgroundPixels(image, new Rgba32(20, 20, 20, 255)).Should().BeGreaterThan(0);
    }

    [Test]
    public void Render_OversizedLayoutBounds_ScalesDownToFitCanvasWithoutThrowing()
    {
        var settings = new ImageSettings
        {
            Width = 240,
            Height = 120,
            Margin = 12,
            BackgroundColor = Color.FromArgb(10, 10, 10)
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
        CountNonBackgroundPixels(image, new Rgba32(10, 10, 10, 255)).Should().BeGreaterThan(0);
    }

    private static int CountNonBackgroundPixels(SixLabors.ImageSharp.Image<Rgba32> image, Rgba32 background)
    {
        var count = 0;
        for (var y = 0; y < image.Height; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                if (image[x, y] != background)
                {
                    count++;
                }
            }
        }

        return count;
    }
}
