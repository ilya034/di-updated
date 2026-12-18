using Autofac;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Generation;

namespace TagsCloudContainer.Core.DI;

public class CoreModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterModule<ReadingModule>();
        builder.RegisterModule<PreprocessingModule>();
        builder.RegisterModule<LayoutModule>();
        builder.RegisterModule<RenderingModule>();

        builder.RegisterType<WordCounter>()
            .As<IWordCounter>()
            .SingleInstance();

        builder.RegisterType<TextAnalyzer>()
            .As<ITextAnalyzer>()
            .SingleInstance();

        builder.RegisterType<TagCloudGenerator>()
            .As<ITagCloudGenerator>()
            .SingleInstance();
    }
}
