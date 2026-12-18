using Autofac;
using TagsCloudContainer.Core.Coloring;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Core.DI;

public class RenderingModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<DrawingColorParser>()
            .As<IColorParser>()
            .SingleInstance();

        builder.RegisterType<PaletteWordColorizer>()
            .Keyed<IWordColorizer>(CloudSettings.DefaultColorizerName)
            .SingleInstance();

        builder.RegisterType<SystemFontProvider>()
            .As<IFontProvider>()
            .SingleInstance();

        builder.RegisterType<SystemDrawingTextMeasurer>()
            .As<ITextMeasurer>()
            .SingleInstance();

        builder.RegisterType<SystemDrawingCloudRenderer>()
            .As<ICloudRenderer>()
            .SingleInstance();

        builder.RegisterType<PngImageEncoder>()
            .Keyed<IImageEncoder>(".png")
            .SingleInstance();

        builder.RegisterType<JpegImageEncoder>()
            .Keyed<IImageEncoder>(".jpg")
            .Keyed<IImageEncoder>(".jpeg")
            .SingleInstance();

        builder.RegisterType<BmpImageEncoder>()
            .Keyed<IImageEncoder>(".bmp")
            .SingleInstance();

        builder.RegisterType<GifImageEncoder>()
            .Keyed<IImageEncoder>(".gif")
            .SingleInstance();

        builder.RegisterType<ImageSaver>()
            .As<IImageSaver>()
            .SingleInstance();
    }
}
