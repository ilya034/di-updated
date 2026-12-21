using TagsCloudContainer.Core.Common;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Cli;

public class CircularLayoutSettingsProvider : ILayoutSettingsProvider
{
    public const string AlgorithmName = "circular";

    public IEnumerable<ILayoutAlgorithmSettings> CreateSettings(CliOptions options)
    {
        var spiralSteps = options.SpiralSteps.NonEmptyOrDefault(ArchimedeanSpiralSettings.Default.SpiralStep);
        var angleSteps = options.AngleSteps.NonEmptyOrDefault(ArchimedeanSpiralSettings.Default.AngleStep);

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
}
