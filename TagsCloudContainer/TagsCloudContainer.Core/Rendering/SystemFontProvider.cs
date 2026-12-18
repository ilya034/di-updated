using SixLabors.Fonts;

namespace TagsCloudContainer.Core.Rendering;

public class SystemFontProvider : IFontProvider
{
    private static readonly string[] PreferredDefaultFamilies =
    [
        "DejaVu Sans",
        "Liberation Sans",
        "Bitstream Vera Sans",
        "Cantarell",
        "Adwaita Sans",
        "Arial",
        "Segoe UI"
    ];

    private readonly IReadOnlyFontCollection fontCollection;
    private readonly Lazy<FontFamily> defaultFamily;

    public SystemFontProvider()
        : this(SystemFonts.Collection)
    {
    }

    public SystemFontProvider(IReadOnlyFontCollection fontCollection)
    {
        this.fontCollection = fontCollection;
        defaultFamily = new Lazy<FontFamily>(ResolveDefaultFamily);
    }

    public Font GetFont(string? fontFamily, float fontSize)
    {
        if (!float.IsFinite(fontSize) || fontSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fontSize), fontSize, "Font size must be positive and finite.");
        }

        var family = string.IsNullOrWhiteSpace(fontFamily)
            ? defaultFamily.Value
            : ResolveNamedFamily(fontFamily);

        return family.CreateFont(fontSize, FontStyle.Regular);
    }

    private FontFamily ResolveNamedFamily(string fontFamily)
    {
        if (!fontCollection.TryGet(fontFamily, out var family))
        {
            throw new InvalidOperationException($"Font family '{fontFamily}' was not found in installed system fonts.");
        }

        return family;
    }

    private FontFamily ResolveDefaultFamily()
    {
        foreach (var candidate in PreferredDefaultFamilies)
        {
            if (fontCollection.TryGet(candidate, out var preferred))
            {
                return preferred;
            }
        }

        using var enumerator = fontCollection.Families.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            throw new InvalidOperationException("No system fonts are available.");
        }

        return enumerator.Current;
    }
}
