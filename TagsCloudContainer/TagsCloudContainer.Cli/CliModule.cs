using Autofac;
using TagsCloudContainer.Core.DI;

namespace TagsCloudContainer.Cli;

public class CliModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterModule<CoreModule>();

        builder.RegisterType<CircularLayoutSettingsProvider>()
            .Keyed<ILayoutSettingsProvider>(CircularLayoutSettingsProvider.AlgorithmName)
            .SingleInstance();

        builder.RegisterType<CloudGenerationRequestFactory>()
            .AsSelf()
            .SingleInstance();

        builder.RegisterType<CliApplication>()
            .AsSelf()
            .SingleInstance();
    }
}
