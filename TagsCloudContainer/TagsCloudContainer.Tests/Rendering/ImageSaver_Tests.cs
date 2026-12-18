using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class ImageSaver_Tests : TempDirectoryFixture
{
    private readonly ImageSaver saver = new(TestIndex.From<IImageEncoder>((".png", new PngImageEncoder())));

    protected override bool CreateDirectoryOnSetUp => false;

    [Test]
    public void Save_NestedDirectoryAndPngPath_CreatesDirectoryAndWritesValidPng()
    {
        var outputPath = Path.Combine(TempDirectory, "nested", "cloud.png");
        using var image = new Image<Rgba32>(80, 50, new Rgba32(15, 25, 35, 255));

        saver.Save(image, outputPath);

        File.Exists(outputPath).Should().BeTrue();
        using var loaded = Image.Load<Rgba32>(outputPath);
        loaded.Width.Should().Be(80);
        loaded.Height.Should().Be(50);
    }

    [Test]
    public void Save_UnsupportedExtension_ThrowsNotSupportedExceptionWithoutCreatingFile()
    {
        var outputPath = Path.Combine(TempDirectory, "nested", "cloud.gif");
        using var image = new Image<Rgba32>(32, 32);

        var act = () => saver.Save(image, outputPath);

        act.Should().Throw<NotSupportedException>();
        File.Exists(outputPath).Should().BeFalse();
        Directory.Exists(TempDirectory).Should().BeFalse();
    }
}
