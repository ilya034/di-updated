using Autofac;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Cli;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Cli;

[TestFixture]
public class CliApplication_Tests : TempDirectoryFixture
{

    [Test]
    public void Run_WithValidArguments_GeneratesPngWithRequestedSizeAndColors()
    {
        var inputPath = Path.Combine(TempDirectory, "words.txt");
        var outputPath = Path.Combine(TempDirectory, "cloud.png");
        File.WriteAllLines(inputPath, ["Облако", "облако", "облако", "Теги", "теги", "код", "и", "в", "на"]);

        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        using var container = Program.CreateContainer();
        var app = container.Resolve<CliApplication>();

        var exitCode = app.Run(
        [
            "-i", inputPath,
            "-o", outputPath,
            "--width", "400",
            "--height", "260",
            "--bg", "#101820",
            "--colors", "#FF4040,#40FF80",
            "--min-font", "16",
            "--max-font", "48"
        ], stdout, stderr);

        exitCode.Should().Be(0);
        stderr.ToString().Should().BeEmpty();
        stdout.ToString().Should().Contain(outputPath);
        File.Exists(outputPath).Should().BeTrue();

        var bytes = File.ReadAllBytes(outputPath);
        bytes.Take(8).Should().Equal(0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A);

        using var image = Image.Load<Rgba32>(outputPath);
        image.Width.Should().Be(400);
        image.Height.Should().Be(260);
        image[0, 0].Should().Be(new Rgba32(0x10, 0x18, 0x20, 0xFF));

        var hasDrawnPixels = false;
        for (var y = 0; y < image.Height && !hasDrawnPixels; y++)
        {
            for (var x = 0; x < image.Width; x++)
            {
                if (image[x, y] != new Rgba32(0x10, 0x18, 0x20, 0xFF))
                {
                    hasDrawnPixels = true;
                    break;
                }
            }
        }

        hasDrawnPixels.Should().BeTrue();
    }

    [Test]
    public void Run_WithMultipleSpiralSteps_GeneratesDistinctCloudsFromSingleText()
    {
        var inputPath = Path.Combine(TempDirectory, "words.txt");
        var outputPath = Path.Combine(TempDirectory, "cloud.png");
        File.WriteAllLines(inputPath,
        [
            "архитектура", "архитектура", "архитектура",
            "контейнер", "контейнер",
            "зависимости", "полиморфизм", "тесты", "спираль", "облако", "теги"
        ]);

        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        using var container = Program.CreateContainer();
        var app = container.Resolve<CliApplication>();

        var exitCode = app.Run(
        [
            "-i", inputPath,
            "-o", outputPath,
            "--width", "500",
            "--height", "350",
            "--spiral-steps", "0.5,4.0",
            "--angle-steps", "0.05,0.4"
        ], stdout, stderr);

        exitCode.Should().Be(0);

        var firstPath = Path.Combine(TempDirectory, "cloud_1.png");
        var fourthPath = Path.Combine(TempDirectory, "cloud_4.png");
        File.Exists(firstPath).Should().BeTrue();
        File.Exists(Path.Combine(TempDirectory, "cloud_2.png")).Should().BeTrue();
        File.Exists(Path.Combine(TempDirectory, "cloud_3.png")).Should().BeTrue();
        File.Exists(fourthPath).Should().BeTrue();

        File.ReadAllBytes(firstPath).Should().NotEqual(File.ReadAllBytes(fourthPath));
    }

    [Test]
    public void Run_WithMissingRequiredArguments_ReturnsNonZeroExitCode()
    {
        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        using var container = Program.CreateContainer();
        var app = container.Resolve<CliApplication>();

        var exitCode = app.Run([], stdout, stderr);

        exitCode.Should().Be(1);
    }

    [Test]
    public void Run_WithMissingInputFile_ReturnsNonZeroExitCodeAndWritesError()
    {
        var missingPath = Path.Combine(TempDirectory, "does_not_exist.txt");
        var outputPath = Path.Combine(TempDirectory, "cloud.png");

        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        using var container = Program.CreateContainer();
        var app = container.Resolve<CliApplication>();

        var exitCode = app.Run(["-i", missingPath, "-o", outputPath], stdout, stderr);

        exitCode.Should().Be(1);
        stderr.ToString().Should().Contain("Error:");
    }

    [Test]
    public void Run_WithHelpFlag_ReturnsZeroExitCode()
    {
        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        using var container = Program.CreateContainer();
        var app = container.Resolve<CliApplication>();

        var exitCode = app.Run(["--help"], stdout, stderr);

        exitCode.Should().Be(0);
    }
}
