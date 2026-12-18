using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Analysis;

public class WordCounter : IWordCounter
{
    public IReadOnlyList<WeightedWord> Count(IEnumerable<string> words)
    {
        return words
            .GroupBy(word => word, StringComparer.Ordinal)
            .Select(group => new WeightedWord(group.Key, group.Count()))
            .ToArray();
    }
}
