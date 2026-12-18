using Autofac;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Layout;

namespace TagsCloudContainer.Core.DI;

public class LayoutModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<ArchimedeanSpiralGenerator>()
            .As<ISpiralGenerator>()
            .InstancePerDependency();

        builder.RegisterType<CircularCloudLayoutAlgorithm>()
            .Keyed<ICloudLayoutAlgorithm>(CloudSettings.DefaultAlgorithmName)
            .SingleInstance();

        builder.RegisterType<LinearFontSizeCalculator>()
            .As<IFontSizeCalculator>()
            .SingleInstance();
    }
}
