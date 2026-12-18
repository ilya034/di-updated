using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Coloring;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Tests.Coloring;

[TestFixture]
public class PaletteWordColorizer_Tests
{
    private readonly PaletteWordColorizer colorizer = new();

    [Test]
    public void GetColor_SingleColorPalette_AlwaysReturnsThatColor()
    {
        var singleColor = Color.FromArgb(10, 20, 30);
        IReadOnlyList<Color> palette = [singleColor];

        var first = colorizer.GetColor(CreateContext(0, 3, palette));
        var second = colorizer.GetColor(CreateContext(1, 3, palette));
        var third = colorizer.GetColor(CreateContext(2, 3, palette));

        first.Should().Be(singleColor);
        second.Should().Be(singleColor);
        third.Should().Be(singleColor);
    }

    [Test]
    public void GetColor_MultiColorPalette_CyclesDeterministicallyByIndex()
    {
        var red = Color.FromArgb(255, 0, 0);
        var green = Color.FromArgb(0, 255, 0);
        var blue = Color.FromArgb(0, 0, 255);
        IReadOnlyList<Color> palette = [red, green, blue];

        var actual = Enumerable.Range(0, 5)
            .Select(index => colorizer.GetColor(CreateContext(index, 5, palette)))
            .ToArray();

        actual.Should().Equal(red, green, blue, red, green);
    }

    [Test]
    public void GetColor_EmptyPalette_ThrowsArgumentException()
    {
        var context = CreateContext(0, 1, []);

        var act = () => colorizer.GetColor(context);

        act.Should().Throw<ArgumentException>();
    }

    private static ColoringContext CreateContext(int index, int totalCount, IReadOnlyList<Color> palette)
    {
        return new ColoringContext(
            new WeightedWord($"word{index}", 1),
            index,
            totalCount,
            1,
            5,
            palette);
    }
}
