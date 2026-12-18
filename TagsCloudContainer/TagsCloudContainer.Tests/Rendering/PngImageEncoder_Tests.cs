using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class PngImageEncoder_Tests
{
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    [Test]
    public void Encode_ValidImage_WritesValidPngSignatureAndDecodesWithSameDimensions()
    {
        var encoder = new PngImageEncoder();
        using var image = new Image<Rgba32>(64, 48, new Rgba32(10, 20, 30, 255));
        using var stream = new MemoryStream();

        encoder.Encode(image, stream);
        var bytes = stream.ToArray();

        bytes.Length.Should().BeGreaterThan(PngSignature.Length);
        bytes.Take(PngSignature.Length).Should().Equal(PngSignature);

        stream.Position = 0;
        using var decoded = Image.Load<Rgba32>(stream);
        decoded.Width.Should().Be(64);
        decoded.Height.Should().Be(48);
        decoded[0, 0].Should().Be(new Rgba32(10, 20, 30, 255));
    }
}
