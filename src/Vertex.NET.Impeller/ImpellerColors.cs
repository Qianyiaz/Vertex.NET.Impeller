namespace Vertex.NET.Impeller;

/// <summary>
///     Common named colors for <see cref="ImpellerColor" />, modelled after
///     MAUI / WPF <c>Colors</c>.
/// </summary>
public static class ImpellerColors
{
    // Neutrals
    public static readonly ImpellerColor Transparent = new(0f, 0f, 0f, 0f);
    public static readonly ImpellerColor Clear = new(0f, 0f, 0f, 0f);
    public static readonly ImpellerColor Black = new(0f, 0f, 0f, 1f);
    public static readonly ImpellerColor White = new(1f, 1f, 1f, 1f);
    public static readonly ImpellerColor WhiteSmoke = ImpellerColor.FromHex("#F5F5F5");
    public static readonly ImpellerColor Gainsboro = ImpellerColor.FromHex("#DCDCDC");
    public static readonly ImpellerColor LightGray = ImpellerColor.FromHex("#D3D3D3");
    public static readonly ImpellerColor Silver = ImpellerColor.FromHex("#C0C0C0");
    public static readonly ImpellerColor Gray = ImpellerColor.FromHex("#808080");
    public static readonly ImpellerColor Grey = Gray;
    public static readonly ImpellerColor DimGray = ImpellerColor.FromHex("#696969");
    public static readonly ImpellerColor DarkGray = ImpellerColor.FromHex("#A9A9A9");

    // Primary / secondary
    public static readonly ImpellerColor Red = ImpellerColor.FromHex("#FF0000");
    public static readonly ImpellerColor DarkRed = ImpellerColor.FromHex("#8B0000");
    public static readonly ImpellerColor LightRed = ImpellerColor.FromHex("#FF6B6B");
    public static readonly ImpellerColor Green = ImpellerColor.FromHex("#008000");
    public static readonly ImpellerColor Lime = ImpellerColor.FromHex("#00FF00");
    public static readonly ImpellerColor DarkGreen = ImpellerColor.FromHex("#006400");
    public static readonly ImpellerColor LightGreen = ImpellerColor.FromHex("#90EE90");
    public static readonly ImpellerColor Blue = ImpellerColor.FromHex("#0000FF");
    public static readonly ImpellerColor DarkBlue = ImpellerColor.FromHex("#00008B");
    public static readonly ImpellerColor LightBlue = ImpellerColor.FromHex("#ADD8E6");
    public static readonly ImpellerColor Yellow = ImpellerColor.FromHex("#FFFF00");
    public static readonly ImpellerColor LightYellow = ImpellerColor.FromHex("#FFFFE0");
    public static readonly ImpellerColor Cyan = ImpellerColor.FromHex("#00FFFF");
    public static readonly ImpellerColor Aqua = ImpellerColor.FromHex("#00FFFF");
    public static readonly ImpellerColor LightCyan = ImpellerColor.FromHex("#E0FFFF");
    public static readonly ImpellerColor Magenta = ImpellerColor.FromHex("#FF00FF");
    public static readonly ImpellerColor Fuchsia = ImpellerColor.FromHex("#FF00FF");

    // Common named colors
    public static readonly ImpellerColor Orange = ImpellerColor.FromHex("#FFA500");
    public static readonly ImpellerColor DarkOrange = ImpellerColor.FromHex("#FF8C00");
    public static readonly ImpellerColor OrangeRed = ImpellerColor.FromHex("#FF4500");
    public static readonly ImpellerColor Coral = ImpellerColor.FromHex("#FF7F50");
    public static readonly ImpellerColor Tomato = ImpellerColor.FromHex("#FF6347");
    public static readonly ImpellerColor Salmon = ImpellerColor.FromHex("#FA8072");
    public static readonly ImpellerColor LightSalmon = ImpellerColor.FromHex("#FFA07A");
    public static readonly ImpellerColor Crimson = ImpellerColor.FromHex("#DC143C");
    public static readonly ImpellerColor Pink = ImpellerColor.FromHex("#FFC0CB");
    public static readonly ImpellerColor LightPink = ImpellerColor.FromHex("#FFB6C1");
    public static readonly ImpellerColor HotPink = ImpellerColor.FromHex("#FF69B4");
    public static readonly ImpellerColor DeepPink = ImpellerColor.FromHex("#FF1493");
    public static readonly ImpellerColor Purple = ImpellerColor.FromHex("#800080");
    public static readonly ImpellerColor DarkViolet = ImpellerColor.FromHex("#9400D3");
    public static readonly ImpellerColor Violet = ImpellerColor.FromHex("#EE82EE");
    public static readonly ImpellerColor Indigo = ImpellerColor.FromHex("#4B0082");
    public static readonly ImpellerColor Brown = ImpellerColor.FromHex("#A52A2A");
    public static readonly ImpellerColor Beige = ImpellerColor.FromHex("#F5F5DC");
    public static readonly ImpellerColor Ivory = ImpellerColor.FromHex("#FFFFF0");
    public static readonly ImpellerColor Khaki = ImpellerColor.FromHex("#F0E68C");
    public static readonly ImpellerColor Gold = ImpellerColor.FromHex("#FFD700");
    public static readonly ImpellerColor Wheat = ImpellerColor.FromHex("#F5DEB3");
    public static readonly ImpellerColor Lavender = ImpellerColor.FromHex("#E6E6FA");
    public static readonly ImpellerColor PeachPuff = ImpellerColor.FromHex("#FFDAB9");
    public static readonly ImpellerColor MistyRose = ImpellerColor.FromHex("#FFE4E1");

    // Blues / teals / greens
    public static readonly ImpellerColor SkyBlue = ImpellerColor.FromHex("#87CEEB");
    public static readonly ImpellerColor DeepSkyBlue = ImpellerColor.FromHex("#00BFFF");
    public static readonly ImpellerColor DodgerBlue = ImpellerColor.FromHex("#1E90FF");
    public static readonly ImpellerColor CornflowerBlue = ImpellerColor.FromHex("#6495ED");
    public static readonly ImpellerColor RoyalBlue = ImpellerColor.FromHex("#4169E1");
    public static readonly ImpellerColor MidnightBlue = ImpellerColor.FromHex("#191970");
    public static readonly ImpellerColor SteelBlue = ImpellerColor.FromHex("#4682B4");
    public static readonly ImpellerColor SlateGray = ImpellerColor.FromHex("#708090");
    public static readonly ImpellerColor Teal = ImpellerColor.FromHex("#008080");
    public static readonly ImpellerColor Turquoise = ImpellerColor.FromHex("#40E0D0");
    public static readonly ImpellerColor SeaGreen = ImpellerColor.FromHex("#2E8B57");
    public static readonly ImpellerColor ForestGreen = ImpellerColor.FromHex("#228B22");
    public static readonly ImpellerColor SpringGreen = ImpellerColor.FromHex("#00FF7F");
    public static readonly ImpellerColor Navy = ImpellerColor.FromHex("#000080");
    public static readonly ImpellerColor Olive = ImpellerColor.FromHex("#808000");
    public static readonly ImpellerColor Maroon = ImpellerColor.FromHex("#800000");

    // Grayscale conveniences
    public static readonly ImpellerColor Gray25 = ImpellerColor.FromRgb(64, 64, 64);
    public static readonly ImpellerColor Gray50 = ImpellerColor.FromRgb(128, 128, 128);
    public static readonly ImpellerColor Gray75 = ImpellerColor.FromRgb(191, 191, 191);
}
