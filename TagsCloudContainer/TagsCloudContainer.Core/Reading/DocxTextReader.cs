using System.IO.Compression;
using System.Xml.Linq;

namespace TagsCloudContainer.Core.Reading;

public class DocxTextReader : ITextReader
{
    private const string DocumentEntryPath = "word/document.xml";
    private static readonly XNamespace WordNamespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    public string Read(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Input file not found: '{filePath}'.", filePath);
        }

        using var archive = ZipFile.OpenRead(filePath);
        var documentEntry = archive.GetEntry(DocumentEntryPath)
            ?? throw new InvalidDataException($"DOCX file '{filePath}' does not contain '{DocumentEntryPath}'.");

        using var entryStream = documentEntry.Open();
        var document = XDocument.Load(entryStream);

        var paragraphs = document
            .Descendants(WordNamespace + "p")
            .Select(paragraph => string.Concat(paragraph.Descendants(WordNamespace + "t").Select(text => text.Value)));

        return string.Join(Environment.NewLine, paragraphs);
    }
}
