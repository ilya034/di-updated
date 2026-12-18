using Autofac;

namespace TagsCloudContainer.Cli;

public static class Program
{
    public static int Main(string[] args)
    {
        using var container = CreateContainer();
        var application = container.Resolve<CliApplication>();
        return application.Run(args);
    }

    public static IContainer CreateContainer()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<CliModule>();
        return builder.Build();
    }
}
