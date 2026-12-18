using System.Drawing;
using TagsCloudContainer.Core.Domain;

namespace TagsCloudContainer.Core.Rendering;

public interface ITextMeasurer
{
    Size Measure(string text, FontSettings fontSettings, float fontSize);
}
