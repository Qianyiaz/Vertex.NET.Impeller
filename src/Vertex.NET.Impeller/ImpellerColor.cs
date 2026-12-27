using System;

namespace Vertex.NET.Impeller;

/// <summary>
///     0..255 channel helpers, packed integer conversion, blending, and hex
///     parsing for <see cref="ImpellerColor" />.
/// </summary>
public partial struct ImpellerColor
{
    #region 0..255 helpers

    /// <summary>Creates an opaque color from 0..255 red, green and blue components.</summary>
    public static ImpellerColor FromRgb(byte r, byte g, byte b) =>
        new(r / 255f, g / 255f, b / 255f, 1f);

    /// <summary>Creates a color from 0..255 alpha, red, green and blue components.</summary>
    public static ImpellerColor FromArgb(byte a, byte r, byte g, byte b) =>
        new(r / 255f, g / 255f, b / 255f, a / 255f);

    /// <summary>Creates a color from a 0xAARRGGBB packed value.</summary>
    public static ImpellerColor FromArgb(uint argb) =>
        new(
            ((argb >> 16) & 0xFF) / 255f,
            ((argb >> 8) & 0xFF) / 255f,
            (argb & 0xFF) / 255f,
            ((argb >> 24) & 0xFF) / 255f);

    /// <summary>Creates a color from a 0xAARRGGBB packed value.</summary>
    public static ImpellerColor FromArgb(int argb) => FromArgb(unchecked((uint)argb));

    /// <summary>Creates a color from a 0xRRGGBBAA packed value.</summary>
    public static ImpellerColor FromRgba(uint rgba) =>
        new(
            ((rgba >> 24) & 0xFF) / 255f,
            ((rgba >> 16) & 0xFF) / 255f,
            ((rgba >> 8) & 0xFF) / 255f,
            (rgba & 0xFF) / 255f);

    /// <summary>Creates a color from a 0xRRGGBBAA packed value.</summary>
    public static ImpellerColor FromRgba(int rgba) => FromRgba(unchecked((uint)rgba));

    /// <summary>Alpha component as a 0..255 byte.</summary>
    public byte A => ToByte(Alpha);

    /// <summary>Red component as a 0..255 byte.</summary>
    public byte R => ToByte(Red);

    /// <summary>Green component as a 0..255 byte.</summary>
    public byte G => ToByte(Green);

    /// <summary>Blue component as a 0..255 byte.</summary>
    public byte B => ToByte(Blue);

    /// <summary>Packs this color into a 0xAARRGGBB value.</summary>
    public uint ToArgb() => ((uint)A << 24) | ((uint)R << 16) | ((uint)G << 8) | B;

    /// <summary>Packs this color into a 0xRRGGBBAA value.</summary>
    public uint ToRgba() => ((uint)R << 24) | ((uint)G << 16) | ((uint)B << 8) | A;

    /// <summary>Returns a copy of this color with the given 0..1 alpha.</summary>
    public ImpellerColor WithAlpha(float alpha) => new(Red, Green, Blue, alpha);

    /// <summary>Returns a copy of this color with the given 0..255 alpha.</summary>
    public readonly ImpellerColor WithAlpha(byte alpha) => new(Red, Green, Blue, alpha / 255f);

    /// <summary>Returns a copy of this color with the given 0..1 red component.</summary>
    public ImpellerColor WithRed(float red) => new(red, Green, Blue, Alpha);

    /// <summary>Returns a copy of this color with the given 0..1 green component.</summary>
    public ImpellerColor WithGreen(float green) => new(Red, green, Blue, Alpha);

    /// <summary>Returns a copy of this color with the given 0..1 blue component.</summary>
    public ImpellerColor WithBlue(float blue) => new(Red, Green, blue, Alpha);

    /// <summary>Linearly interpolates between two colors.</summary>
    public static ImpellerColor Lerp(ImpellerColor a, ImpellerColor b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return new(
            a.Red + (b.Red - a.Red) * t,
            a.Green + (b.Green - a.Green) * t,
            a.Blue + (b.Blue - a.Blue) * t,
            a.Alpha + (b.Alpha - a.Alpha) * t);
    }

    /// <summary>Linearly interpolates from this color toward <paramref name="other" />.</summary>
    public ImpellerColor LerpTo(ImpellerColor other, float t) => Lerp(this, other, t);

    /// <summary>Returns the color with each RGB channel multiplied by alpha.</summary>
    public ImpellerColor Premultiply() =>
        new(Red * Alpha, Green * Alpha, Blue * Alpha, Alpha);

    /// <summary>
    ///     Parses a CSS-style hex string. Supports <c>#RGB</c>, <c>#RRGGBB</c>,
    ///     and <c>#AARRGGBB</c> / <c>#ARGB</c> (alpha first, .NET/MAUI style).
    /// </summary>
    public static ImpellerColor FromHex(string hex)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(hex);
        var span = hex.AsSpan().Trim();
        if (span.Length > 0 && span[0] == '#')
            span = span[1..];

        switch (span.Length)
        {
            case 3:
                return FromRgb(Expand(span[0]), Expand(span[1]), Expand(span[2]));
            case 4:
                return FromArgb(Expand(span[0]), Expand(span[1]), Expand(span[2]), Expand(span[3]));
            case 6:
                return FromRgb(ParseByte(span[..2]), ParseByte(span[2..4]), ParseByte(span[4..6]));
            case 8:
                return FromArgb(ParseByte(span[..2]), ParseByte(span[2..4]), ParseByte(span[4..6]), ParseByte(span[6..8]));
            default:
                throw new FormatException($"Unsupported hex color format '{hex}'.");
        }
    }

    private static byte ToByte(float value) =>
        (byte)MathF.Round(Math.Clamp(value, 0f, 1f) * 255f);

    private static int HexValue(char c) => c switch
    {
        >= '0' and <= '9' => c - '0',
        >= 'a' and <= 'f' => c - 'a' + 10,
        >= 'A' and <= 'F' => c - 'A' + 10,
        _ => throw new FormatException($"Invalid hex character '{c}'.")
    };

    private static byte Expand(char c) => (byte)(HexValue(c) * 17);

    private static byte ParseByte(ReadOnlySpan<char> s) =>
        (byte)((HexValue(s[0]) << 4) | HexValue(s[1]));

    #endregion
}
