using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Coloring;

namespace TagsCloudContainer.Tests.Coloring;

[TestFixture]
public class DrawingColorParser_Tests
{
    private readonly DrawingColorParser parser = new();

    [TestCase("#0F8", 255, 0, 255, 136)]
    [TestCase("#0F88", 136, 0, 255, 136)]
    [TestCase("#102030", 255, 16, 32, 48)]
    [TestCase("#FF6B6B80", 128, 255, 107, 107)]
    [TestCase("CornflowerBlue", 255, 100, 149, 237)]
    [TestCase("cornflowerblue", 255, 100, 149, 237)]
    [TestCase("  #FF0000  ", 255, 255, 0, 0)]
    public void Parse_ValidColorFormat_ReturnsExpectedColor(string value, byte a, byte r, byte g, byte b)
    {
        var color = parser.Parse(value);

        color.ToArgb().Should().Be(Color.FromArgb(a, r, g, b).ToArgb());
    }

    [TestCase("#12")]
    [TestCase("#GGGGGG")]
    [TestCase("NotARealColor")]
    [TestCase("Control")]
    public void Parse_InvalidColorFormat_ThrowsFormatException(string value)
    {
        var act = () => parser.Parse(value);

        act.Should().Throw<FormatException>();
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Parse_EmptyOrWhitespace_ThrowsArgumentException(string value)
    {
        var act = () => parser.Parse(value);

        act.Should().Throw<ArgumentException>();
    }
}
