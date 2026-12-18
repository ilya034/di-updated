using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Cli;
using TagsCloudContainer.Core.Coloring;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Cli;

[TestFixture]
public class CloudGenerationRequestFactory_Tests
{
    private readonly CloudGenerationRequestFactory factory = new(
        new DrawingColorParser(),
        TestIndex.From<ILayoutSettingsProvider>(
            (CircularLayoutSettingsProvider.AlgorithmName, new CircularLayoutSettingsProvider())));

    [Test]
    public void Create_SingleConfiguration_MapsAllOptionsAndPreservesOutputPath()
    {
        var options = new CliOptions
        {
            InputPath = "words.txt",
            OutputPath = Path.Combine("out", "cloud.png"),
            Width = 640,
            Height = 480,
            Margin = 16,
            FontFamily = "DejaVu Sans",
            MinFontSize = 12f,
            MaxFontSize = 60f,
            WordPadding = 6,
            BackgroundColor = "#102030",
            Colors = ["#FF0000", "Blue"],
            Algorithms = ["circular"],
            ColorizerName = "palette",
            SpiralSteps = [1.2],
            AngleSteps = [0.1]
        };

        var requests = factory.Create(options);

        requests.Should().HaveCount(1);
        var request = requests[0];
        request.OutputPath.Should().Be(Path.Combine("out", "cloud.png"));
        request.Settings.Image.Width.Should().Be(640);
        request.Settings.Image.Height.Should().Be(480);
        request.Settings.Image.Margin.Should().Be(16);
        request.Settings.Image.BackgroundColor.ToArgb().Should().Be(Color.FromArgb(255, 16, 32, 48).ToArgb());
        request.Settings.Image.Palette.Select(c => c.ToArgb()).Should().Equal(
            Color.FromArgb(255, 255, 0, 0).ToArgb(),
            Color.Blue.ToArgb());
        request.Settings.Font.FontFamily.Should().Be("DejaVu Sans");
        request.Settings.Font.MinFontSize.Should().Be(12f);
        request.Settings.Font.MaxFontSize.Should().Be(60f);
        request.Settings.Font.WordPadding.Should().Be(6);
        request.Settings.ColorizerName.Should().Be("palette");

        var layout = request.Settings.Layout.Should().BeOfType<CircularLayoutSettings>().Subject;
        layout.Spiral.SpiralStep.Should().Be(1.2);
        layout.Spiral.AngleStep.Should().Be(0.1);
    }

    [Test]
    public void Create_WithoutColors_UsesDefaultPalette()
    {
        var options = new CliOptions
        {
            InputPath = "words.txt",
            OutputPath = "cloud.png",
            Colors = []
        };

        var requests = factory.Create(options);

        requests.Should().HaveCount(1);
        requests[0].Settings.Image.Palette.Should().Equal(ImageSettings.DefaultPalette);
    }

    [Test]
    public void Create_MultipleSpiralAndAngleSteps_CreatesIndexedRequestsForAllCombinations()
    {
        var options = new CliOptions
        {
            InputPath = "words.txt",
            OutputPath = Path.Combine("out", "cloud.png"),
            Algorithms = ["circular"],
            SpiralSteps = [0.5, 2.0],
            AngleSteps = [0.05, 0.2]
        };

        var requests = factory.Create(options);

        requests.Should().HaveCount(4);
        requests.Select(r => r.OutputPath).Should().Equal(
            Path.Combine("out", "cloud_1.png"),
            Path.Combine("out", "cloud_2.png"),
            Path.Combine("out", "cloud_3.png"),
            Path.Combine("out", "cloud_4.png"));
        requests.Select(r => ((CircularLayoutSettings)r.Settings.Layout).Spiral)
            .Select(s => (s.SpiralStep, s.AngleStep))
            .Should().Equal(
            (0.5, 0.05),
            (0.5, 0.2),
            (2.0, 0.05),
            (2.0, 0.2));
    }
}
