namespace TagsCloudContainer.Core.Domain;

public record CloudGenerationRequest
{
    public CloudGenerationRequest(string outputPath, CloudSettings? settings = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        OutputPath = outputPath;
        Settings = settings ?? CloudSettings.Default;
    }

    public string OutputPath { get; }

    public CloudSettings Settings { get; }
}
