using System.Drawing;

namespace TagsCloudContainer.Core.Domain;

public record ImageSettings
{
    public const int DefaultWidth = 1200;
    public const int DefaultHeight = 800;
    public const int DefaultMargin = 24;
    public const string DefaultBackgroundColorHex = "#181820";

    public static IReadOnlyList<Color> DefaultPalette { get; } =
    [
        Color.FromArgb(255, 107, 107),
        Color.FromArgb(255, 169, 77),
        Color.FromArgb(255, 212, 59),
        Color.FromArgb(81, 207, 102),
        Color.FromArgb(51, 154, 240),
        Color.FromArgb(132, 94, 247)
    ];

    public static ImageSettings Default { get; } = new();

    public int Width { get; init; } = DefaultWidth;

    public int Height { get; init; } = DefaultHeight;

    public int Margin { get; init; } = DefaultMargin;

    public Color BackgroundColor { get; init; } = Color.FromArgb(24, 24, 32);

    public IReadOnlyList<Color> Palette { get; init; } = DefaultPalette;
}
