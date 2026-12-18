namespace TagsCloudContainer.Core.Domain;

public record FontSettings
{
    public const float DefaultMinFontSize = 14f;
    public const float DefaultMaxFontSize = 72f;
    public const int DefaultWordPadding = 4;

    public static FontSettings Default { get; } = new();

    public string? FontFamily { get; init; }

    public float MinFontSize { get; init; } = DefaultMinFontSize;

    public float MaxFontSize { get; init; } = DefaultMaxFontSize;

    public int WordPadding { get; init; } = DefaultWordPadding;
}
