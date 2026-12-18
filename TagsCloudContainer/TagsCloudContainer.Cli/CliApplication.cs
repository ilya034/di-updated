using CommandLine;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Generation;

namespace TagsCloudContainer.Cli;

public class CliApplication(
    ITextAnalyzer textAnalyzer,
    ITagCloudGenerator tagCloudGenerator,
    CloudGenerationRequestFactory requestFactory)
{
    public int Run(string[] args, TextWriter? standardOutput = null, TextWriter? errorOutput = null)
    {
        var output = standardOutput ?? Console.Out;
        var error = errorOutput ?? Console.Error;

        using var parser = new Parser(settings =>
        {
            settings.HelpWriter = error;
            settings.CaseInsensitiveEnumValues = true;
        });

        var parseResult = parser.ParseArguments<CliOptions>(args);
        return parseResult.MapResult(
            options => RunWithOptions(options, output, error),
            errors => errors.All(e => e.Tag is ErrorType.HelpRequestedError or ErrorType.VersionRequestedError) ? 0 : 1);
    }

    private int RunWithOptions(CliOptions options, TextWriter output, TextWriter error)
    {
        try
        {
            var words = textAnalyzer.AnalyzeFile(options.InputPath);
            var requests = requestFactory.Create(options);

            foreach (var request in requests)
            {
                tagCloudGenerator.Generate(words, request);
                output.WriteLine($"Generated tag cloud: {request.OutputPath}");
            }

            return 0;
        }
        catch (Exception exception)
        {
            error.WriteLine($"Error: {exception.Message}");
            return 1;
        }
    }
}
