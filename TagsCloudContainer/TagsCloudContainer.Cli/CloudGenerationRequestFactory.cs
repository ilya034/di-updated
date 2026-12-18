using TagsCloudContainer.Core.Coloring;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Cli;

public class CloudGenerationRequestFactory(IColorParser colorParser)
{
    public IReadOnlyList<CloudGenerationRequest> Create(CliOptions options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(options.OutputPath);

        var backgroundColor = colorParser.Parse(options.BackgroundColor);
        var parsedPalette = (options.Colors ?? [])
            .Where(color => !string.IsNullOrWhiteSpace(color))
            .Select(colorParser.Parse)
            .ToArray();

        var imageSettings = new ImageSettings
        {
            Width = options.Width,
            Height = options.Height,
            Margin = options.Margin,
            BackgroundColor = backgroundColor,
            Palette = parsedPalette.Length > 0 ? parsedPalette : ImageSettings.DefaultPalette
        };

        var fontSettings = new FontSettings
        {
            FontFamily = string.IsNullOrWhiteSpace(options.FontFamily) ? null : options.FontFamily.Trim(),
            MinFontSize = options.MinFontSize,
            MaxFontSize = options.MaxFontSize,
            WordPadding = options.WordPadding
        };

        var algorithms = NonEmptyOrDefault(
            (options.Algorithms ?? []).Where(name => !string.IsNullOrWhiteSpace(name)).Select(name => name.Trim()),
            CloudSettings.Default.AlgorithmName);
        var spiralSteps = NonEmptyOrDefault(options.SpiralSteps ?? [], ArchimedeanSpiralSettings.Default.SpiralStep);
        var angleSteps = NonEmptyOrDefault(options.AngleSteps ?? [], ArchimedeanSpiralSettings.Default.AngleStep);
        var colorizerName = string.IsNullOrWhiteSpace(options.ColorizerName)
            ? CloudSettings.Default.ColorizerName
            : options.ColorizerName.Trim();

        var combinations = (
            from algorithm in algorithms
            from spiralStep in spiralSteps
            from angleStep in angleSteps
            select new CloudSettings
            {
                Image = imageSettings,
                Font = fontSettings,
                Spiral = new ArchimedeanSpiralSettings
                {
                    SpiralStep = spiralStep,
                    AngleStep = angleStep
                },
                AlgorithmName = algorithm,
                ColorizerName = colorizerName
            }).ToArray();

        if (combinations.Length == 1)
        {
            return [new CloudGenerationRequest(options.OutputPath, combinations[0])];
        }

        return combinations
            .Select((settings, index) => new CloudGenerationRequest(BuildIndexedPath(options.OutputPath, index + 1), settings))
            .ToArray();
    }

    private static T[] NonEmptyOrDefault<T>(IEnumerable<T> values, T defaultValue)
    {
        var items = values.ToArray();
        return items.Length > 0 ? items : [defaultValue];
    }

    private static string BuildIndexedPath(string basePath, int index)
    {
        var directory = Path.GetDirectoryName(basePath);
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(basePath);
        var extension = Path.GetExtension(basePath);
        var indexedFileName = $"{fileNameWithoutExtension}_{index}{extension}";

        return string.IsNullOrEmpty(directory)
            ? indexedFileName
            : Path.Combine(directory, indexedFileName);
    }
}
