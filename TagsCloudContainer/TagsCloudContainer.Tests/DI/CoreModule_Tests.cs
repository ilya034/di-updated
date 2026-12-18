using Autofac;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Coloring;
using TagsCloudContainer.Core.DI;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Generation;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Preprocessing.Filters;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Tests.TestHelpers;
using DrawingColor = System.Drawing.Color;
using DrawingPoint = System.Drawing.Point;
using DrawingRectangle = System.Drawing.Rectangle;
using DrawingSize = System.Drawing.Size;

namespace TagsCloudContainer.Tests.DI;

[TestFixture]
public class CoreModule_Tests : TempDirectoryFixture
{

    [Test]
    public void Container_WithCoreModule_ResolvesPipelineAndGeneratesPngFromTxt()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<CoreModule>();
        using var container = builder.Build();

        var analyzer = container.Resolve<ITextAnalyzer>();
        var generator = container.Resolve<ITagCloudGenerator>();

        var inputPath = Path.Combine(TempDirectory, "words.txt");
        var outputPath = Path.Combine(TempDirectory, "cloud.png");
        File.WriteAllLines(inputPath, ["Облако", "облако", "и", "Теги", "код"]);

        var words = analyzer.AnalyzeFile(inputPath);
        generator.Generate(
            words,
            new CloudGenerationRequest(
                outputPath,
                CloudSettings.Default with
                {
                    Image = ImageSettings.Default with { Width = 320, Height = 200 }
                }));

        File.Exists(outputPath).Should().BeTrue();
        using var image = Image.Load<Rgba32>(outputPath);
        image.Width.Should().Be(320);
        image.Height.Should().Be(200);
    }

    [Test]
    public void LayoutAlgorithm_ResolvedFromContainer_CreatesFreshLayoutersWithRequestedSpiralSettings()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<CoreModule>();
        using var container = builder.Build();

        var algorithm = container.ResolveKeyed<ICloudLayoutAlgorithm>(CloudSettings.DefaultAlgorithmName);

        var first = algorithm.CreateLayouter(CloudSettings.Default with
        {
            Spiral = new ArchimedeanSpiralSettings { Center = new DrawingPoint(10, 20), SpiralStep = 0.5, AngleStep = 0.05 }
        });
        var second = algorithm.CreateLayouter(CloudSettings.Default with
        {
            Spiral = new ArchimedeanSpiralSettings { Center = new DrawingPoint(-40, 80), SpiralStep = 2.0, AngleStep = 0.2 }
        });

        first.PutNextRectangle(new DrawingSize(30, 15));

        first.Should().NotBeSameAs(second);
        first.Center.Should().Be(new DrawingPoint(10, 20));
        second.Center.Should().Be(new DrawingPoint(-40, 80));
        first.Rectangles.Should().HaveCount(1);
        second.Rectangles.Should().BeEmpty();
    }

    [Test]
    public void Container_AdditionalExtensionsRegisteredAfterCoreModule_AreResolvedWithoutModifyingCore()
    {
        var customEncoder = new CustomImageEncoder();
        var customAlgorithm = new CustomLayoutAlgorithm();

        var builder = new ContainerBuilder();
        builder.RegisterModule<CoreModule>();
        builder.RegisterInstance(new ExcludeShortWordsFilter(4)).As<IWordFilter>();
        builder.RegisterInstance(new FixedWordColorizer(DrawingColor.Cyan)).Keyed<IWordColorizer>("fixed");
        builder.RegisterInstance(customEncoder).Keyed<IImageEncoder>(".custom");
        builder.RegisterInstance(customAlgorithm).Keyed<ICloudLayoutAlgorithm>("custom");

        using var container = builder.Build();

        var preprocessor = container.Resolve<IWordPreprocessor>();
        preprocessor.Process(["кот", "облако", "дом", "теги"]).Should().Equal("облако", "теги");

        var generator = container.Resolve<ITagCloudGenerator>();
        var outputPath = Path.Combine(TempDirectory, "result.custom");
        var settings = CloudSettings.Default with
        {
            AlgorithmName = "custom",
            ColorizerName = "fixed",
            Image = ImageSettings.Default with { Width = 200, Height = 120 }
        };

        var items = generator.BuildLayout([new WeightedWord("облако", 3)], settings);
        items.Should().ContainSingle();
        items[0].Color.Should().Be(DrawingColor.Cyan);
        items[0].Bounds.Location.Should().Be(DrawingPoint.Empty);

        generator.Generate([new WeightedWord("облако", 3)], new CloudGenerationRequest(outputPath, settings));
        customEncoder.EncodeCalled.Should().BeTrue();
        customAlgorithm.CreateCalled.Should().BeTrue();
    }

    private sealed class ExcludeShortWordsFilter(int minLength) : IWordFilter
    {
        public bool ShouldInclude(string word) => word.Length >= minLength;
    }

    private sealed class FixedWordColorizer(DrawingColor color) : IWordColorizer
    {
        public DrawingColor GetColor(ColoringContext context) => color;
    }

    private sealed class CustomImageEncoder : IImageEncoder
    {
        public bool EncodeCalled { get; private set; }

        public void Encode(Image image, Stream output) => EncodeCalled = true;
    }

    private sealed class CustomLayoutAlgorithm : ICloudLayoutAlgorithm
    {
        public bool CreateCalled { get; private set; }

        public ICloudLayouter CreateLayouter(CloudSettings settings)
        {
            CreateCalled = true;
            return new CustomLayouter();
        }
    }

    private sealed class CustomLayouter : ICloudLayouter
    {
        public DrawingPoint Center => DrawingPoint.Empty;

        public IReadOnlyList<DrawingRectangle> Rectangles { get; } = [];

        public DrawingRectangle PutNextRectangle(DrawingSize rectangleSize) => new(DrawingPoint.Empty, rectangleSize);
    }
}
