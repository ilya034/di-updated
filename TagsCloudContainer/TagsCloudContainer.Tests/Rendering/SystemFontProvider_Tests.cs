using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class SystemFontProvider_Tests
{
    private readonly SystemFontProvider provider = new();

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void GetFont_NullOrWhitespaceFamily_ReturnsAvailableSystemFontWithRequestedSize(string? fontFamily)
    {
        using var font = provider.GetFont(fontFamily, 24f);

        font.Should().NotBeNull();
        font.Size.Should().Be(24f);
        font.Name.Should().NotBeNullOrWhiteSpace();
    }

    [Test]
    public void GetFont_NonExistentFamily_ThrowsInvalidOperationException()
    {
        var act = () => provider.GetFont("Definitely_NonExistent_Font_Family_12345", 20f);

        act.Should().Throw<InvalidOperationException>();
    }

    [TestCase(0f)]
    [TestCase(-10f)]
    [TestCase(float.NaN)]
    [TestCase(float.PositiveInfinity)]
    public void GetFont_InvalidSize_ThrowsArgumentOutOfRangeException(float size)
    {
        var act = () => provider.GetFont(null, size);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
