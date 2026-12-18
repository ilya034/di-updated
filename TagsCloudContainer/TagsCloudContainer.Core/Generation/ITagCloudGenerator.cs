using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Generation;

public interface ITagCloudGenerator
{
    IReadOnlyList<TagLayoutItem> BuildLayout(IReadOnlyList<WeightedWord> words, CloudSettings settings);

    void Generate(IReadOnlyList<WeightedWord> words, CloudGenerationRequest request);
}
