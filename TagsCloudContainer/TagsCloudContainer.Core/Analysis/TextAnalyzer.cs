using Autofac.Features.Indexed;
using TagsCloudContainer.Core.Common;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Reading;
using TagsCloudContainer.Core.Tokenization;

namespace TagsCloudContainer.Core.Analysis;

public class TextAnalyzer(
    IIndex<string, ITextReader> readers,
    ITextTokenizer tokenizer,
    IWordPreprocessor preprocessor,
    IWordCounter wordCounter) : ITextAnalyzer
{
    public IReadOnlyList<WeightedWord> AnalyzeFile(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var reader = readers.GetByFileExtension(filePath, "input file format");
        var content = reader.Read(filePath);
        var rawWords = tokenizer.Tokenize(content);
        var processedWords = preprocessor.Process(rawWords);
        return wordCounter.Count(processedWords);
    }
}
