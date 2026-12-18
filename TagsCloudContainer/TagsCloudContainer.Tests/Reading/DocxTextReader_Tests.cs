using System.IO.Compression;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Reading;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Reading;

[TestFixture]
public class DocxTextReader_Tests : TempDirectoryFixture
{
    private readonly DocxTextReader reader = new();

    [Test]
    public void Read_NonExistentFile_ThrowsFileNotFoundException()
    {
        var missingPath = Path.Combine(TempDirectory, "missing.docx");

        var act = () => reader.Read(missingPath);

        act.Should().Throw<FileNotFoundException>();
    }

    [Test]
    public void Read_ArchiveWithoutDocumentXml_ThrowsInvalidDataException()
    {
        var filePath = Path.Combine(TempDirectory, "empty.docx");
        using (var archive = ZipFile.Open(filePath, ZipArchiveMode.Create))
        {
            var entry = archive.CreateEntry("other.txt");
            using var writer = new StreamWriter(entry.Open());
            writer.Write("not a docx");
        }

        var act = () => reader.Read(filePath);

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void Read_NotAZipArchive_ThrowsInvalidDataException()
    {
        var filePath = Path.Combine(TempDirectory, "corrupt.docx");
        File.WriteAllText(filePath, "plain text, not zip");

        var act = () => reader.Read(filePath);

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void Read_ValidDocxWithMultipleParagraphsAndRuns_ReturnsLinesJoinedByNewLine()
    {
        var filePath = Path.Combine(TempDirectory, "words.docx");
        DocxTestHelper.WriteDocxRuns(filePath,
        [
            ["Об", "лако"],
            ["тегов"],
            ["Cloud", "Container"]
        ]);

        var actual = reader.Read(filePath);

        actual.Should().Be(string.Join(Environment.NewLine, "Облако", "тегов", "CloudContainer"));
    }
}
