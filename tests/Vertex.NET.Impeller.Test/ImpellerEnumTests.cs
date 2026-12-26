namespace Vertex.NET.Impeller.Test;

public class ImpellerEnumTests
{
    // ────────────────────────────────────────────────────────────
    // Enum value tests
    // ────────────────────────────────────────────────────────────

    [TestCase(ImpellerTileMode.TileModeClamp, 0)]
    [TestCase(ImpellerTileMode.TileModeRepeat, 1)]
    [TestCase(ImpellerTileMode.TileModeMirror, 2)]
    [TestCase(ImpellerTileMode.TileModeDecal, 3)]
    public void ImpellerTileMode_Values_ShouldMatch(ImpellerTileMode mode, int expected)
        => Assert.That((int)mode, Is.EqualTo(expected));

    [TestCase(ImpellerPixelFormat.PixelFormatRgba8888, 0)]
    public void ImpellerPixelFormat_Values_ShouldMatch(ImpellerPixelFormat format, int expected)
        => Assert.That((int)format, Is.EqualTo(expected));

    [TestCase(ImpellerTextAlignment.TextAlignmentLeft, 0)]
    [TestCase(ImpellerTextAlignment.TextAlignmentRight, 1)]
    [TestCase(ImpellerTextAlignment.TextAlignmentCenter, 2)]
    public void ImpellerTextAlignment_Values_ShouldMatch(ImpellerTextAlignment align, int expected)
        => Assert.That((int)align, Is.EqualTo(expected));

    [TestCase(ImpellerBlendMode.BlendModeClear, 0)]
    [TestCase(ImpellerBlendMode.BlendModeSource, 1)]
    [TestCase(ImpellerBlendMode.BlendModeSourceOver, 3)]
    public void ImpellerBlendMode_Values_ShouldMatch(ImpellerBlendMode mode, int expected)
        => Assert.That((int)mode, Is.EqualTo(expected));

    [TestCase(ImpellerBlurStyle.BlurStyleNormal, 0)]
    [TestCase(ImpellerBlurStyle.BlurStyleSolid, 1)]
    [TestCase(ImpellerBlurStyle.BlurStyleOuter, 2)]
    [TestCase(ImpellerBlurStyle.BlurStyleInner, 3)]
    public void ImpellerBlurStyle_Values_ShouldMatch(ImpellerBlurStyle style, int expected)
        => Assert.That((int)style, Is.EqualTo(expected));

    [TestCase(ImpellerStrokeCap.StrokeCapButt, 0)]
    [TestCase(ImpellerStrokeCap.StrokeCapRound, 1)]
    [TestCase(ImpellerStrokeCap.StrokeCapSquare, 2)]
    public void ImpellerStrokeCap_Values_ShouldMatch(ImpellerStrokeCap cap, int expected)
        => Assert.That((int)cap, Is.EqualTo(expected));

    [TestCase(ImpellerStrokeJoin.StrokeJoinMiter, 0)]
    [TestCase(ImpellerStrokeJoin.StrokeJoinRound, 1)]
    [TestCase(ImpellerStrokeJoin.StrokeJoinBevel, 2)]
    public void ImpellerStrokeJoin_Values_ShouldMatch(ImpellerStrokeJoin join, int expected)
        => Assert.That((int)join, Is.EqualTo(expected));

    [TestCase(ImpellerFillType.FillTypeNonZero, 0)]
    [TestCase(ImpellerFillType.FillTypeOdd, 1)]
    public void ImpellerFillType_Values_ShouldMatch(ImpellerFillType fillType, int expected)
        => Assert.That((int)fillType, Is.EqualTo(expected));

    [TestCase(ImpellerClipOperation.ClipOperationDifference, 0)]
    [TestCase(ImpellerClipOperation.ClipOperationIntersect, 1)]
    public void ImpellerClipOperation_Values_ShouldMatch(ImpellerClipOperation op, int expected)
        => Assert.That((int)op, Is.EqualTo(expected));

    [TestCase(ImpellerDrawStyle.DrawStyleFill, 0)]
    [TestCase(ImpellerDrawStyle.DrawStyleStroke, 1)]
    [TestCase(ImpellerDrawStyle.DrawStyleStrokeAndFill, 2)]
    public void ImpellerDrawStyle_Values_ShouldMatch(ImpellerDrawStyle style, int expected)
        => Assert.That((int)style, Is.EqualTo(expected));

    [TestCase(ImpellerColorSpace.ColorSpaceSrgb, 0)]
    [TestCase(ImpellerColorSpace.ColorSpaceExtendedSrgb, 1)]
    [TestCase(ImpellerColorSpace.ColorSpaceDisplayP3, 2)]
    public void ImpellerColorSpace_Values_ShouldMatch(ImpellerColorSpace colorSpace, int expected)
        => Assert.That((int)colorSpace, Is.EqualTo(expected));

    [TestCase(ImpellerFontStyle.FontStyleNormal, 0)]
    [TestCase(ImpellerFontStyle.FontStyleItalic, 1)]
    public void ImpellerFontStyle_Values_ShouldMatch(ImpellerFontStyle style, int expected)
        => Assert.That((int)style, Is.EqualTo(expected));

    [TestCase(ImpellerFontWeight.FontWeight100, 0)]
    [TestCase(ImpellerFontWeight.FontWeight400, 3)]
    [TestCase(ImpellerFontWeight.FontWeight900, 8)]
    public void ImpellerFontWeight_Values_ShouldMatch(ImpellerFontWeight weight, int expected)
        => Assert.That((int)weight, Is.EqualTo(expected));

    [TestCase(ImpellerTextDirection.TextDirectionRtl, 0)]
    [TestCase(ImpellerTextDirection.TextDirectionLtr, 1)]
    public void ImpellerTextDirection_Values_ShouldMatch(ImpellerTextDirection direction, int expected)
        => Assert.That((int)direction, Is.EqualTo(expected));

    [TestCase(ImpellerTextureSampling.TextureSamplingNearestNeighbor, 0)]
    [TestCase(ImpellerTextureSampling.TextureSamplingLinear, 1)]
    public void ImpellerTextureSampling_Values_ShouldMatch(ImpellerTextureSampling sampling, int expected)
        => Assert.That((int)sampling, Is.EqualTo(expected));
}
