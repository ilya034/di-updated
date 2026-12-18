using System.Drawing;

namespace TagsCloudContainer.Core.Rendering;

public class SystemFontProvider : IFontProvider
{
    private static readonly string[] PreferredDefaultFamilies =
    [
        "Segoe UI",
        "Arial",
        "DejaVu Sans",
        "Liberation Sans",
        "Calibri",
        "Tahoma",
        "Verdana"
    ];

    private readonly Dictionary<string, string> availableFamilies;
    private readonly Lazy<string> defaultFamily;

    public SystemFontProvider()
        : this(GetInstalledFontFamilyNames())
    {
    }

    internal SystemFontProvider(IEnumerable<string> fontFamilyNames)
    {
        ArgumentNullException.ThrowIfNull(fontFamilyNames);

        availableFamilies = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in fontFamilyNames)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                availableFamilies.TryAdd(name, name);
            }
        }

        defaultFamily = new Lazy<string>(ResolveDefaultFamily);
    }

    public Font GetFont(string? fontFamily, float fontSize)
    {
        if (!float.IsFinite(fontSize) || fontSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fontSize), fontSize, "Font size must be positive and finite.");
        }

        var familyName = string.IsNullOrWhiteSpace(fontFamily)
            ? defaultFamily.Value
            : ResolveNamedFamily(fontFamily.Trim());

        return new Font(familyName, fontSize, FontStyle.Regular, GraphicsUnit.Pixel);
    }

    private string ResolveNamedFamily(string fontFamily)
    {
        if (!availableFamilies.TryGetValue(fontFamily, out var resolved))
        {
            throw new InvalidOperationException($"Font family '{fontFamily}' was not found in installed system fonts.");
        }

        return resolved;
    }

    private string ResolveDefaultFamily()
    {
        foreach (var candidate in PreferredDefaultFamilies)
        {
            if (availableFamilies.TryGetValue(candidate, out var preferred))
            {
                return preferred;
            }
        }

        using var enumerator = availableFamilies.Values.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            throw new InvalidOperationException("No system fonts are available.");
        }

        return enumerator.Current;
    }

    private static IReadOnlyList<string> GetInstalledFontFamilyNames()
    {
        var families = FontFamily.Families;
        var names = new List<string>(families.Length);
        foreach (var family in families)
        {
            using (family)
            {
                names.Add(family.Name);
            }
        }

        return names;
    }
}
