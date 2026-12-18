using System.IO.Compression;
using System.Xml.Linq;

namespace TagsCloudContainer.Tests.TestHelpers;

internal static class DocxTestHelper
{
    private static readonly XNamespace WordNamespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    public static void WriteDocx(string filePath, params string[] paragraphs)
    {
        WriteDocxRuns(filePath, paragraphs.Select(p => new[] { p }));
    }

    public static void WriteDocxRuns(string filePath, IEnumerable<string[]> paragraphRuns)
    {
        var body = new XElement(
            WordNamespace + "body",
            paragraphRuns.Select(runs => new XElement(
                WordNamespace + "p",
                runs.Select(run => new XElement(
                    WordNamespace + "r",
                    new XElement(WordNamespace + "t", run))))));

        var document = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement(
                WordNamespace + "document",
                new XAttribute(XNamespace.Xmlns + "w", WordNamespace),
                body));

        using var archive = ZipFile.Open(filePath, ZipArchiveMode.Create);
        var entry = archive.CreateEntry("word/document.xml");
        using var stream = entry.Open();
        document.Save(stream);
    }
}
