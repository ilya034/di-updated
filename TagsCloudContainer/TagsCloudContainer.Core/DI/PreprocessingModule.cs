using Autofac;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Preprocessing.Filters;
using TagsCloudContainer.Core.Preprocessing.Transformers;

namespace TagsCloudContainer.Core.DI;

public class PreprocessingModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<DefaultBoringWordsProvider>()
            .As<IBoringWordsProvider>()
            .SingleInstance();

        builder.RegisterType<LowerCaseWordTransformer>()
            .As<IWordTransformer>()
            .SingleInstance();

        builder.RegisterType<BoringWordsFilter>()
            .As<IWordFilter>()
            .SingleInstance();

        builder.RegisterType<WordPreprocessor>()
            .As<IWordPreprocessor>()
            .SingleInstance();
    }
}
