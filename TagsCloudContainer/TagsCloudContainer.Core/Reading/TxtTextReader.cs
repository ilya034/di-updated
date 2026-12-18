namespace TagsCloudContainer.Core.Reading;

public class TxtTextReader : ITextReader
{
    public string Read(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Input file not found: '{filePath}'.", filePath);
        }

        return File.ReadAllText(filePath);
    }
}
