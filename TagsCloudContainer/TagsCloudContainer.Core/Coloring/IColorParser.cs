using System.Drawing;

namespace TagsCloudContainer.Core.Coloring;

public interface IColorParser
{
    Color Parse(string value);
}
