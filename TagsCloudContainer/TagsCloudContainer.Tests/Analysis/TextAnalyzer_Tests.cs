using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Preprocessing.Filters;
using TagsCloudContainer.Core.Preprocessing.Transformers;
using TagsCloudContainer.Core.Reading;
using TagsCloudContainer.Core.Tokenization;
using TagsCloudContainer.Tests.TestHelpers;

namespace TagsCloudContainer.Tests.Analysis;

[TestFixture]
public class TextAnalyzer_Tests : TempDirectoryFixture
{
    private TextAnalyzer textAnalyzer = null!;

    [SetUp]
    public void SetUp()
    {
        textAnalyzer = new TextAnalyzer(
            TestIndex.From<ITextReader>((".txt", new TxtTextReader())),
            new LineTextTokenizer(),
            new WordPreprocessor(
                [new LowerCaseWordTransformer()],
                [new BoringWordsFilter([new DefaultBoringWordsProvider()])]),
            new WordCounter());
    }

    [Test]
    public void AnalyzeFile_TxtWithMixedCaseBoringWordsAndDuplicates_ProducesNormalizedFrequencies()
    {
        var filePath = Path.Combine(TempDirectory, "sample.txt");
        File.WriteAllLines(filePath, [
            "Облако",
            "и",
            "  облако ",
            "ТЕГ",
            "для",
            "",
            "ОБЛАКО",
            "на",
            "Тег",
            "Код"
        ]);

        var result = textAnalyzer.AnalyzeFile(filePath);

        result.Should().BeEquivalentTo(
        [
            new WeightedWord("облако", 3),
            new WeightedWord("тег", 2),
            new WeightedWord("код", 1)
        ]);
    }
}
