using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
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
        using var image = ImageTestHelper.CreateSolidBitmap(80, 50, Color.FromArgb(15, 25, 35));

        saver.Save(image, outputPath);

        File.Exists(outputPath).Should().BeTrue();
        using var loaded = new Bitmap(outputPath);
        loaded.Width.Should().Be(80);
        loaded.Height.Should().Be(50);
    }

    [Test]
    public void Save_UnsupportedExtension_ThrowsNotSupportedExceptionWithoutCreatingFile()
    {
        var outputPath = Path.Combine(TempDirectory, "nested", "cloud.tiff");
        using var image = ImageTestHelper.CreateSolidBitmap(32, 32, Color.Black);

        var act = () => saver.Save(image, outputPath);

        act.Should().Throw<NotSupportedException>();
        File.Exists(outputPath).Should().BeFalse();
        Directory.Exists(TempDirectory).Should().BeFalse();
    }
}
