using CommandLine;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Cli;

public class CliOptions
{
    [Option('i', "input", Required = true, HelpText = "Path to input file (.txt or .docx, one word per line/paragraph).")]
    public string InputPath { get; set; } = string.Empty;

    [Option('o', "output", Required = true, HelpText = "Path to output image file (.png, .jpg, .jpeg, .bmp, .gif).")]
    public string OutputPath { get; set; } = string.Empty;

    [Option("width", Default = ImageSettings.DefaultWidth, HelpText = "Image width in pixels.")]
    public int Width { get; set; } = ImageSettings.DefaultWidth;

    [Option("height", Default = ImageSettings.DefaultHeight, HelpText = "Image height in pixels.")]
    public int Height { get; set; } = ImageSettings.DefaultHeight;

    [Option("margin", Default = ImageSettings.DefaultMargin, HelpText = "Image margin in pixels.")]
    public int Margin { get; set; } = ImageSettings.DefaultMargin;

    [Option("font", Required = false, HelpText = "Font family name.")]
    public string? FontFamily { get; set; }

    [Option("min-font", Default = FontSettings.DefaultMinFontSize, HelpText = "Minimum font size.")]
    public float MinFontSize { get; set; } = FontSettings.DefaultMinFontSize;

    [Option("max-font", Default = FontSettings.DefaultMaxFontSize, HelpText = "Maximum font size.")]
    public float MaxFontSize { get; set; } = FontSettings.DefaultMaxFontSize;

    [Option("word-padding", Default = FontSettings.DefaultWordPadding, HelpText = "Padding around each word in pixels.")]
    public int WordPadding { get; set; } = FontSettings.DefaultWordPadding;

    [Option("bg", Default = ImageSettings.DefaultBackgroundColorHex, HelpText = "Background color (HEX like #181820 or known color name).")]
    public string BackgroundColor { get; set; } = ImageSettings.DefaultBackgroundColorHex;

    [Option("colors", Separator = ',', HelpText = "Word colors separated by comma (HEX or known color names).")]
    public IEnumerable<string> Colors { get; set; } = [];

    [Option("algorithms", Separator = ',', Default = new[] { CircularLayoutSettingsProvider.AlgorithmName }, HelpText = "Layout algorithm names separated by comma.")]
    public IEnumerable<string> Algorithms { get; set; } = [CircularLayoutSettingsProvider.AlgorithmName];

    [Option("colorizer", Default = CloudSettings.DefaultColorizerName, HelpText = "Word colorizer name.")]
    public string ColorizerName { get; set; } = CloudSettings.DefaultColorizerName;

    [Option("spiral-steps", Separator = ',', Default = new[] { ArchimedeanSpiralSettings.DefaultSpiralStep }, HelpText = "Archimedean spiral step values separated by comma.")]
    public IEnumerable<double> SpiralSteps { get; set; } = [ArchimedeanSpiralSettings.DefaultSpiralStep];

    [Option("angle-steps", Separator = ',', Default = new[] { ArchimedeanSpiralSettings.DefaultAngleStep }, HelpText = "Archimedean spiral angle step values separated by comma.")]
    public IEnumerable<double> AngleSteps { get; set; } = [ArchimedeanSpiralSettings.DefaultAngleStep];
}
