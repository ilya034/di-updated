using Autofac.Features.Indexed;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Coloring;
using TagsCloudContainer.Core.Common;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Core.Generation;

public class TagCloudGenerator(
    IIndex<Type, ICloudLayoutAlgorithm> layoutAlgorithms,
    IFontSizeCalculator fontSizeCalculator,
    ITextMeasurer textMeasurer,
    IIndex<string, IWordColorizer> colorizers,
    ICloudRenderer cloudRenderer,
    IImageSaver imageSaver) : ITagCloudGenerator
{
    public IReadOnlyList<TagLayoutItem> BuildLayout(IReadOnlyList<WeightedWord> words, CloudSettings settings)
    {
        if (words.Count == 0)
        {
            return [];
        }

        var orderedWords = words
            .OrderByDescending(word => word.Frequency)
            .ThenBy(word => word.Value, StringComparer.Ordinal)
            .ToArray();

        var maxFrequency = orderedWords[0].Frequency;
        var minFrequency = orderedWords[^1].Frequency;

        var layouter = layoutAlgorithms
            .GetRequired(settings.Layout.GetType(), "layout algorithm")
            .CreateLayouter(settings.Layout);
        var colorizer = colorizers.GetRequired(settings.ColorizerName, "word colorizer");

        var items = new TagLayoutItem[orderedWords.Length];
        for (var i = 0; i < orderedWords.Length; i++)
        {
            var word = orderedWords[i];
            var fontSize = fontSizeCalculator.Calculate(
                word.Frequency,
                minFrequency,
                maxFrequency,
                settings.Font.MinFontSize,
                settings.Font.MaxFontSize);

            var size = textMeasurer.Measure(word.Value, settings.Font, fontSize);
            var bounds = layouter.PutNextRectangle(size);
            var color = colorizer.GetColor(new ColoringContext(
                word,
                i,
                orderedWords.Length,
                minFrequency,
                maxFrequency,
                settings.Image.Palette));

            items[i] = new TagLayoutItem(word, bounds, fontSize, color);
        }

        return items;
    }

    public void Generate(IReadOnlyList<WeightedWord> words, CloudGenerationRequest request)
    {
        var items = BuildLayout(words, request.Settings);
        using var image = cloudRenderer.Render(items, request.Settings.Image, request.Settings.Font);
        imageSaver.Save(image, request.OutputPath);
    }
}
