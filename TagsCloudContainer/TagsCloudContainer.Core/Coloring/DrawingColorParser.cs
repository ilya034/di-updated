using System.Drawing;
using System.Globalization;

namespace TagsCloudContainer.Core.Coloring;

public class DrawingColorParser : IColorParser
{
    public Color Parse(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        var trimmed = value.Trim();
        if (trimmed.StartsWith('#'))
        {
            return ParseHex(trimmed, value);
        }

        var namedColor = Color.FromName(trimmed);
        if (namedColor.IsKnownColor && !namedColor.IsSystemColor)
        {
            return namedColor;
        }

        throw CreateFormatException(value);
    }

    private static Color ParseHex(string trimmed, string originalValue)
    {
        var hex = trimmed.AsSpan(1);
        return hex.Length switch
        {
            3 when TryParseShortHex(hex, out var r, out var g, out var b) => Color.FromArgb(255, r, g, b),
            4 when TryParseShortHex(hex[..3], out var r, out var g, out var b)
                   && TryParseHexNibble(hex[3], out var a) => Color.FromArgb(a, r, g, b),
            6 when TryParseFullHex(hex, out var r, out var g, out var b) => Color.FromArgb(255, r, g, b),
            8 when TryParseFullHex(hex[..6], out var r, out var g, out var b)
                   && byte.TryParse(hex[6..8], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var a)
                => Color.FromArgb(a, r, g, b),
            _ => throw CreateFormatException(originalValue)
        };
    }

    private static bool TryParseShortHex(ReadOnlySpan<char> hex, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        return TryParseHexNibble(hex[0], out r)
               && TryParseHexNibble(hex[1], out g)
               && TryParseHexNibble(hex[2], out b);
    }

    private static bool TryParseHexNibble(char ch, out byte value)
    {
        if (byte.TryParse([ch], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var nibble))
        {
            value = (byte)(nibble * 17);
            return true;
        }

        value = 0;
        return false;
    }

    private static bool TryParseFullHex(ReadOnlySpan<char> hex, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        return byte.TryParse(hex[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r)
               && byte.TryParse(hex[2..4], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g)
               && byte.TryParse(hex[4..6], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b);
    }

    private static FormatException CreateFormatException(string value) =>
        new($"Unsupported color format: '{value}'. Use HEX (#RGB, #RGBA, #RRGGBB, #RRGGBBAA) or a known color name.");
}
