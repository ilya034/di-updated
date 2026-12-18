using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class PngImageEncoder_Tests
{
    [Test]
    public void Encode_ValidImage_WritesValidPngSignatureAndDecodesWithSameDimensions()
    {
        var encoder = new PngImageEncoder();
        using var image = new Image<Rgba32>(64, 48, new Rgba32(10, 20, 30, 255));
        using var stream = new MemoryStream();

        encoder.Encode(image, stream);
        var bytes = stream.ToArray();

        bytes.Length.Should().BeGreaterThan(ImageTestHelper.PngSignature.Length);
        bytes.Take(ImageTestHelper.PngSignature.Length).Should().Equal(ImageTestHelper.PngSignature);

        stream.Position = 0;
        using var decoded = Image.Load<Rgba32>(stream);
        decoded.Width.Should().Be(64);
        decoded.Height.Should().Be(48);
        decoded[0, 0].Should().Be(new Rgba32(10, 20, 30, 255));
    }
}
