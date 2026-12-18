using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Core.Domain;

public record CloudSettings
{
    public const string DefaultAlgorithmName = "circular";
    public const string DefaultColorizerName = "palette";

    public static CloudSettings Default { get; } = new();

    public ImageSettings Image { get; init; } = ImageSettings.Default;

    public FontSettings Font { get; init; } = FontSettings.Default;

    public ArchimedeanSpiralSettings Spiral { get; init; } = ArchimedeanSpiralSettings.Default;

    public string AlgorithmName { get; init; } = DefaultAlgorithmName;

    public string ColorizerName { get; init; } = DefaultColorizerName;
}
