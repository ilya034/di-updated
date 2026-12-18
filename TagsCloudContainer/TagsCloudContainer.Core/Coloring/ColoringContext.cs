using System.Drawing;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Coloring;

public record ColoringContext(
    WeightedWord Word,
    int Index,
    int TotalCount,
    int MinFrequency,
    int MaxFrequency,
    IReadOnlyList<Color> Palette);
