using Autofac;
using TagsCloudContainer.Core.Analysis;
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
            .Keyed<ICloudLayoutAlgorithm>(typeof(CircularLayoutSettings))
            .SingleInstance();

        builder.RegisterType<LinearFontSizeCalculator>()
            .As<IFontSizeCalculator>()
            .SingleInstance();
    }
}
