using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Cli;

public interface ILayoutSettingsProvider
{
    IEnumerable<ILayoutAlgorithmSettings> CreateSettings(CliOptions options);
}
