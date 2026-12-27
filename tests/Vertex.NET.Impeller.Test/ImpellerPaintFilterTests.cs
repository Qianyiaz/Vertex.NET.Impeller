namespace Vertex.NET.Impeller.Test;

public class ImpellerPaintFilterTests
{
    // ────────────────────────────────────────────────────────────
    // Paint / ColorFilter / ImageFilter / MaskFilter
    // ────────────────────────────────────────────────────────────

    [Test]
    public void ColorFilterCreateBlendNew_ShouldReturnNonNull()
    {
        var color = new ImpellerColor { Red = 1.0f, Green = 0, Blue = 0, Alpha = 1.0f };
        using var filter = Impeller.ColorFilterCreateBlendNew(color, ImpellerBlendMode.BlendModeSourceOver);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void ColorFilterCreateColorMatrixNew_ShouldReturnNonNull()
    {
        var matrix = default(ImpellerColorMatrix);
        using var filter = Impeller.ColorFilterCreateColorMatrixNew(matrix);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void PaintNew_AndDispose_ShouldNotThrow()
    {
        using var paint = Impeller.PaintNew();
        Assert.That(paint.IsNull, Is.False);
    }

    [Test]
    public void Paint_SetColorAndBlendMode_ShouldNotThrow()
    {
        using var paint = Impeller.PaintNew();
        paint.SetColor(new ImpellerColor { Red = 1, Green = 0, Blue = 0, Alpha = 1 });
        paint.SetBlendMode(ImpellerBlendMode.BlendModeMultiply);
    }

    [Test]
    public void Paint_SetStrokeProperties_ShouldNotThrow()
    {
        using var paint = Impeller.PaintNew();
        paint.SetStrokeWidth(5.0f);
        paint.SetStrokeCap(ImpellerStrokeCap.StrokeCapRound);
        paint.SetStrokeJoin(ImpellerStrokeJoin.StrokeJoinBevel);
    }

    [Test]
    public void Paint_SetStrokeMiter_ShouldNotThrow()
    {
        using var paint = Impeller.PaintNew();
        paint.SetStrokeMiter(4.0f);
    }

    [Test]
    public void Paint_SetColorFilter_ShouldNotThrow()
    {
        using var paint = Impeller.PaintNew();
        var color = new ImpellerColor { Red = 1f, Green = 0, Blue = 0, Alpha = 1f };
        using var filter = Impeller.ColorFilterCreateBlendNew(color, ImpellerBlendMode.BlendModeSourceOver);
        paint.SetColorFilter(filter);
    }

    [Test]
    public void Paint_SetMaskFilter_ShouldNotThrow()
    {
        using var paint = Impeller.PaintNew();
        using var filter = Impeller.MaskFilterCreateBlurNew(ImpellerBlurStyle.BlurStyleNormal, 2.0f);
        paint.SetMaskFilter(filter);
    }

    [Test]
    public void Paint_SetImageFilter_ShouldNotThrow()
    {
        using var paint = Impeller.PaintNew();
        using var filter = Impeller.ImageFilterCreateBlurNew(1.0f, 1.0f, ImpellerTileMode.TileModeClamp);
        paint.SetImageFilter(filter);
    }

    [TestCase(ImpellerDrawStyle.DrawStyleFill)]
    [TestCase(ImpellerDrawStyle.DrawStyleStroke)]
    [TestCase(ImpellerDrawStyle.DrawStyleStrokeAndFill)]
    public void Paint_SetDrawStyle_ShouldNotThrow(ImpellerDrawStyle style)
    {
        using var paint = Impeller.PaintNew();
        paint.SetDrawStyle(style);
    }

    [Test]
    public void MaskFilterCreateBlur_ShouldReturnNonNull()
    {
        using var filter = Impeller.MaskFilterCreateBlurNew(ImpellerBlurStyle.BlurStyleNormal, 2.0f);
        Assert.That(filter.IsNull, Is.False);
    }

    [TestCase(ImpellerBlurStyle.BlurStyleNormal)]
    [TestCase(ImpellerBlurStyle.BlurStyleSolid)]
    [TestCase(ImpellerBlurStyle.BlurStyleOuter)]
    [TestCase(ImpellerBlurStyle.BlurStyleInner)]
    public void MaskFilterCreateBlur_AllStyles_ShouldReturnNonNull(ImpellerBlurStyle style)
    {
        using var filter = Impeller.MaskFilterCreateBlurNew(style, 3.0f);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void ImageFilterCreateBlur_ShouldReturnNonNull()
    {
        using var filter = Impeller.ImageFilterCreateBlurNew(1.0f, 1.0f, ImpellerTileMode.TileModeClamp);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void ImageFilterCreateBlur_LargeRadius_ShouldReturnNonNull()
    {
        using var filter = Impeller.ImageFilterCreateBlurNew(50.0f, 50.0f, ImpellerTileMode.TileModeClamp);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void ImageFilterCreateDilateNew_ShouldReturnNonNull()
    {
        using var filter = Impeller.ImageFilterCreateDilateNew(1.0f, 1.0f);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void ImageFilterCreateErodeNew_ShouldReturnNonNull()
    {
        using var filter = Impeller.ImageFilterCreateErodeNew(1.0f, 1.0f);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void ImageFilterCreateMatrixNew_ShouldReturnNonNull()
    {
        var matrix = default(ImpellerMatrix);
        const ImpellerTextureSampling sampling = default;
        using var filter = Impeller.ImageFilterCreateMatrixNew(matrix, sampling);
        Assert.That(filter.IsNull, Is.False);
    }

    [Test]
    public void ImageFilterCreateComposeNew_ShouldReturnNonNull()
    {
        using var outer = Impeller.ImageFilterCreateBlurNew(1.0f, 1.0f, ImpellerTileMode.TileModeClamp);
        using var inner = Impeller.ImageFilterCreateDilateNew(1.0f, 1.0f);
        using var composed = Impeller.ImageFilterCreateComposeNew(outer, inner);
        Assert.That(composed.IsNull, Is.False);
    }
}
