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

        var (exitCode, stdout, stderr) = RunCli(
            "-i", inputPath,
            "-o", outputPath,
            "--width", "400",
            "--height", "260",
            "--bg", "#101820",
            "--colors", "#FF4040,#40FF80",
            "--min-font", "16",
            "--max-font", "48");

        exitCode.Should().Be(0);
        stderr.Should().BeEmpty();
        stdout.Should().Contain(outputPath);
        File.Exists(outputPath).Should().BeTrue();

        var bytes = File.ReadAllBytes(outputPath);
        bytes.Take(ImageTestHelper.PngSignature.Length).Should().Equal(ImageTestHelper.PngSignature);

        var expectedBackground = new Rgba32(0x10, 0x18, 0x20, 0xFF);
        using var image = Image.Load<Rgba32>(outputPath);
        image.Width.Should().Be(400);
        image.Height.Should().Be(260);
        image[0, 0].Should().Be(expectedBackground);
        ImageTestHelper.HasNonBackgroundPixels(image, expectedBackground).Should().BeTrue();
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

        var (exitCode, _, _) = RunCli(
            "-i", inputPath,
            "-o", outputPath,
            "--width", "500",
            "--height", "350",
            "--spiral-steps", "0.5,4.0",
            "--angle-steps", "0.05,0.4");

        exitCode.Should().Be(0);

        var outputPaths = Enumerable.Range(1, 4)
            .Select(i => Path.Combine(TempDirectory, $"cloud_{i}.png"))
            .ToArray();
        foreach (var path in outputPaths)
        {
            File.Exists(path).Should().BeTrue();
        }

        File.ReadAllBytes(outputPaths[0]).Should().NotEqual(File.ReadAllBytes(outputPaths[3]));
    }

    [Test]
    public void Run_WithMissingRequiredArguments_ReturnsNonZeroExitCode()
    {
        var (exitCode, _, _) = RunCli();

        exitCode.Should().Be(1);
    }

    [Test]
    public void Run_WithMissingInputFile_ReturnsNonZeroExitCodeAndWritesError()
    {
        var missingPath = Path.Combine(TempDirectory, "does_not_exist.txt");
        var outputPath = Path.Combine(TempDirectory, "cloud.png");

        var (exitCode, _, stderr) = RunCli("-i", missingPath, "-o", outputPath);

        exitCode.Should().Be(1);
        stderr.Should().Contain("Error:");
    }

    [Test]
    public void Run_WithHelpFlag_ReturnsZeroExitCode()
    {
        var (exitCode, _, _) = RunCli("--help");

        exitCode.Should().Be(0);
    }

    private static (int ExitCode, string StdOut, string StdErr) RunCli(params string[] args)
    {
        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        using var container = Program.CreateContainer();
        var app = container.Resolve<CliApplication>();

        var exitCode = app.Run(args, stdout, stderr);
        return (exitCode, stdout.ToString(), stderr.ToString());
    }
}
