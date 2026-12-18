using Autofac;
using TagsCloudContainer.Core.Reading;
using TagsCloudContainer.Core.Tokenization;

namespace TagsCloudContainer.Core.DI;

public class ReadingModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<TxtTextReader>()
            .Keyed<ITextReader>(".txt")
            .SingleInstance();

        builder.RegisterType<DocxTextReader>()
            .Keyed<ITextReader>(".docx")
            .SingleInstance();

        builder.RegisterType<LineTextTokenizer>()
            .As<ITextTokenizer>()
            .SingleInstance();
    }
}
