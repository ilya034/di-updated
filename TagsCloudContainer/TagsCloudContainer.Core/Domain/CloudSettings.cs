using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Core.Domain;

public record CloudSettings
{
    public const string DefaultColorizerName = "palette";

    public static CloudSettings Default { get; } = new();

    public ImageSettings Image { get; init; } = ImageSettings.Default;

    public FontSettings Font { get; init; } = FontSettings.Default;

    public ILayoutAlgorithmSettings Layout { get; init; } = CircularLayoutSettings.Default;

    public string ColorizerName { get; init; } = DefaultColorizerName;
}
