using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Reading;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Reading;

[TestFixture]
public class TxtTextReader_Tests : TempDirectoryFixture
{
    private readonly TxtTextReader reader = new();

    [Test]
    public void Read_NonExistentFile_ThrowsFileNotFoundException()
    {
        var missingPath = Path.Combine(TempDirectory, "missing.txt");

        var act = () => reader.Read(missingPath);

        act.Should().Throw<FileNotFoundException>();
    }

    [Test]
    public void Read_ExistingUtf8File_ReturnsExactContent()
    {
        var filePath = Path.Combine(TempDirectory, "words.txt");
        var expected = "Облако\nтегов\nCloud";
        File.WriteAllText(filePath, expected);

        var actual = reader.Read(filePath);

        actual.Should().Be(expected);
    }
}
