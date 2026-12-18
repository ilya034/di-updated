using System.Drawing;

namespace TagsCloudContainer.Core.Domain;

public record TagLayoutItem(WeightedWord Word, Rectangle Bounds, float FontSize, Color Color);
