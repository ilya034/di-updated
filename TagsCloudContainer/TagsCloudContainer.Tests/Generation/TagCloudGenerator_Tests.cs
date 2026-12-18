using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Coloring;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Generation;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Tests.TestHelpers;
using DrawingColor = System.Drawing.Color;

namespace TagsCloudContainer.Tests.Generation;

[TestFixture]
public class TagCloudGenerator_Tests : TempDirectoryFixture
{
    private TagCloudGenerator generator = null!;

    [SetUp]
    public void SetUp()
    {
        var fontProvider = new SystemFontProvider();
        var circularAlgorithm = new CircularCloudLayoutAlgorithm(
            spiralSettings => new ArchimedeanSpiralGenerator(spiralSettings));

        generator = new TagCloudGenerator(
            TestIndex.From<ICloudLayoutAlgorithm>((CloudSettings.DefaultAlgorithmName, circularAlgorithm)),
            new LinearFontSizeCalculator(),
            new ImageSharpTextMeasurer(fontProvider),
            TestIndex.From<IWordColorizer>((CloudSettings.DefaultColorizerName, new PaletteWordColorizer())),
            new ImageSharpCloudRenderer(fontProvider),
            new ImageSaver(TestIndex.From<IImageEncoder>((".png", new PngImageEncoder()))));
    }

    [Test]
    public void BuildLayout_EmptyWords_ReturnsEmptyList()
    {
        var items = generator.BuildLayout([], CloudSettings.Default);

        items.Should().BeEmpty();
    }

    [Test]
    public void BuildLayout_UnsortedWords_OrdersByFrequencyAssignsMonotonicFontSizesColorsAndNonOverlappingBounds()
    {
        var palette = new[] { DrawingColor.FromArgb(255, 0, 0), DrawingColor.FromArgb(0, 255, 0) };
        var settings = CloudSettings.Default with
        {
            Font = new FontSettings { MinFontSize = 16f, MaxFontSize = 48f },
            Image = ImageSettings.Default with { Palette = palette }
        };
        var words = new[]
        {
            new WeightedWord("rare", 1),
            new WeightedWord("frequent", 10),
            new WeightedWord("medium", 5)
        };

        var items = generator.BuildLayout(words, settings);

        items.Select(i => i.Word.Value).Should().Equal("frequent", "medium", "rare");
        items[0].FontSize.Should().Be(48f);
        items[1].FontSize.Should().BeGreaterThan(items[2].FontSize).And.BeLessThan(items[0].FontSize);
        items[2].FontSize.Should().Be(16f);

        items[0].Color.Should().Be(palette[0]);
        items[1].Color.Should().Be(palette[1]);
        items[2].Color.Should().Be(palette[0]);

        for (var i = 0; i < items.Count; i++)
        {
            for (var j = i + 1; j < items.Count; j++)
            {
                items[i].Bounds.IntersectsWith(items[j].Bounds).Should().BeFalse();
            }
        }
    }

    [Test]
    public void BuildLayout_SingleWord_UsesMaxFontSize()
    {
        var settings = CloudSettings.Default with
        {
            Font = new FontSettings { MinFontSize = 12f, MaxFontSize = 60f }
        };

        var items = generator.BuildLayout([new WeightedWord("solo", 3)], settings);

        items.Should().HaveCount(1);
        items[0].FontSize.Should().Be(60f);
    }

    [Test]
    public void BuildLayout_TwoCallsWithDifferentSpiralSettings_DoNotShareStateAndProduceDifferentLayouts()
    {
        var words = new[]
        {
            new WeightedWord("alpha", 8),
            new WeightedWord("beta", 5),
            new WeightedWord("gamma", 3),
            new WeightedWord("delta", 1)
        };

        var firstSettings = CloudSettings.Default with
        {
            Spiral = new ArchimedeanSpiralSettings { Center = new System.Drawing.Point(0, 0), SpiralStep = 0.5, AngleStep = 0.05 }
        };
        var secondSettings = CloudSettings.Default with
        {
            Spiral = new ArchimedeanSpiralSettings { Center = new System.Drawing.Point(200, -100), SpiralStep = 4.0, AngleStep = 0.4 }
        };

        var firstLayout = generator.BuildLayout(words, firstSettings);
        var secondLayout = generator.BuildLayout(words, secondSettings);

        firstLayout.Select(i => i.Bounds).Should().NotEqual(secondLayout.Select(i => i.Bounds));
    }

    [Test]
    public void Generate_ValidRequest_SavesValidPngWithRequestedDimensions()
    {
        var outputPath = Path.Combine(TempDirectory, "cloud.png");
        var request = new CloudGenerationRequest(
            outputPath,
            CloudSettings.Default with
            {
                Image = ImageSettings.Default with { Width = 400, Height = 250 }
            });
        var words = new[]
        {
            new WeightedWord("облако", 6),
            new WeightedWord("теги", 4),
            new WeightedWord("алгоритм", 2)
        };

        generator.Generate(words, request);

        File.Exists(outputPath).Should().BeTrue();
        using var image = Image.Load<Rgba32>(outputPath);
        image.Width.Should().Be(400);
        image.Height.Should().Be(250);
    }
}
