using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Tests.Analysis;

[TestFixture]
public class WordCounter_Tests
{
    private readonly WordCounter counter = new();

    [Test]
    public void Count_EmptyInput_ReturnsEmptyList()
    {
        counter.Count([]).Should().BeEmpty();
    }

    [Test]
    public void Count_RepeatedWords_DeduplicatesAndCountsFrequencies()
    {
        var words = new[] { "beta", "alpha", "gamma", "alpha", "beta", "alpha" };

        var result = counter.Count(words);

        result.Should().BeEquivalentTo(
        [
            new WeightedWord("alpha", 3),
            new WeightedWord("beta", 2),
            new WeightedWord("gamma", 1)
        ]);
    }
}
