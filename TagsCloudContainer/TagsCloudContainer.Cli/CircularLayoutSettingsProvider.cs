using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Cli;

public class CircularLayoutSettingsProvider : ILayoutSettingsProvider
{
    public const string AlgorithmName = "circular";

    public IEnumerable<ILayoutAlgorithmSettings> CreateSettings(CliOptions options)
    {
        var spiralSteps = NonEmptyOrDefault(options.SpiralSteps ?? [], ArchimedeanSpiralSettings.Default.SpiralStep);
        var angleSteps = NonEmptyOrDefault(options.AngleSteps ?? [], ArchimedeanSpiralSettings.Default.AngleStep);

        return
            from spiralStep in spiralSteps
            from angleStep in angleSteps
            select (ILayoutAlgorithmSettings)new CircularLayoutSettings
            {
                Spiral = new ArchimedeanSpiralSettings
                {
                    SpiralStep = spiralStep,
                    AngleStep = angleStep
                }
            };
    }

    private static T[] NonEmptyOrDefault<T>(IEnumerable<T> values, T defaultValue)
    {
        var items = values.ToArray();
        return items.Length > 0 ? items : [defaultValue];
    }
}
