using System.Runtime.InteropServices;

namespace Vertex.NET.Impeller.Test;

public class ImpellerBindingTests
{
    // ────────────────────────────────────────────────────────────
    // Vulkan loader helper
    // ────────────────────────────────────────────────────────────

    private static IntPtr _vulkanLoader;
    private static IntPtr _vkGetInstanceProcAddr;
    private static bool _vulkanLoaderAttempted;

    private static bool TryLoadVulkanLoader()
    {
        if (_vulkanLoaderAttempted) return _vkGetInstanceProcAddr != IntPtr.Zero;
        _vulkanLoaderAttempted = true;

        string[] candidates = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? ["vulkan-1"]
            : RuntimeInformation.IsOSPlatform(OSPlatform.OSX)
                ? ["libvulkan.dylib", "libvulkan.1.dylib", "vulkan-1"]
                : ["libvulkan.so.1", "libvulkan.so"];

        foreach (var name in candidates)
        {
            if (!NativeLibrary.TryLoad(name, out _vulkanLoader)) continue;
            if (NativeLibrary.TryGetExport(_vulkanLoader, "vkGetInstanceProcAddr", out _vkGetInstanceProcAddr))
                return true;
            NativeLibrary.Free(_vulkanLoader);
            _vulkanLoader = IntPtr.Zero;
        }
        return false;
    }

    private static unsafe void* VulkanProcCallback(void* instance, byte* procName, void* userData)
    {
        if (!TryLoadVulkanLoader()) return null;

        var name = Marshal.PtrToStringAnsi((IntPtr)procName);
        if (name == "vkGetInstanceProcAddr")
            return (void*)_vkGetInstanceProcAddr;

        try
        {
            var getProc = (delegate* unmanaged[Cdecl]<IntPtr, IntPtr, IntPtr>)_vkGetInstanceProcAddr;
            return (void*)getProc((IntPtr)instance, (IntPtr)procName);
        }
        catch
        {
            return null;
        }
    }

    private static unsafe ImpellerContext CreateVulkanContext()
    {
        if (!TryLoadVulkanLoader()) return default;

        try
        {
            var settings = new ImpellerContextVulkanSettings(null, &VulkanProcCallback);
            return Impeller.ContextCreateVulkanNew(Impeller.GetVersion(), settings);
        }
        catch
        {
            return default;
        }
    }

    // ────────────────────────────────────────────────────────────
    // Basic constants / version
    // ────────────────────────────────────────────────────────────

    [Test]
    public void GetVersion_ShouldReturnPositiveVersion()
    {
        var version = Impeller.GetVersion();
        Assert.That(version, Is.GreaterThan(0), "Version should be greater than zero.");
    }

    [Test]
    public void ImpellerConstants_VersionParts_ShouldBeReasonable()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Impeller.IMPELLER_VERSION_MAJOR, Is.GreaterThanOrEqualTo(1));
            Assert.That(Impeller.IMPELLER_VERSION_MINOR, Is.GreaterThanOrEqualTo(0));
            Assert.That(Impeller.IMPELLER_VERSION_PATCH, Is.GreaterThanOrEqualTo(0));
        }
    }

    [Test]
    public void ImpellerColor_Defaults_ShouldBeZero()
    {
        var c = new ImpellerColor();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(c.Red, Is.Zero);
            Assert.That(c.Green, Is.Zero);
            Assert.That(c.Blue, Is.Zero);
            Assert.That(c.Alpha, Is.Zero);
        }
    }

    // ────────────────────────────────────────────────────────────
    // Vulkan backend (runs only when a Vulkan loader is available)
    // ────────────────────────────────────────────────────────────

    [Test]
    public void ContextCreateVulkanNew_AndDispose_ShouldNotThrow()
    {
        var context = CreateVulkanContext();
        if (context.IsNull)
            Assert.Ignore("Vulkan is not available on this machine.");

        try
        {
            Assert.That(context.IsNull, Is.False);
        }
        finally
        {
            context.Dispose();
        }
    }

    [Test]
    public unsafe void ContextGetVulkanInfo_ShouldPopulateStructure()
    {
        var context = CreateVulkanContext();
        if (context.IsNull)
            Assert.Ignore("Vulkan is not available on this machine.");

        try
        {
            ImpellerContextVulkanInfo info = default;
            var success = Impeller.ContextGetVulkanInfo(context, ref info);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(success, Is.True);
                Assert.That((IntPtr)info.VkInstance, Is.Not.EqualTo(IntPtr.Zero));
            }
        }
        finally
        {
            context.Dispose();
        }
    }

    // ────────────────────────────────────────────────────────────
    // macOS-only backends
    // ────────────────────────────────────────────────────────────

    [Test]
    public unsafe void ContextCreateOpenGLESNew_WithDelegateCallback_ShouldSucceed()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Assert.Ignore("OpenGL ES context creation is only tested on macOS.");

        var version = Impeller.GetVersion();
        using var context = Impeller.ContextCreateOpenGLESNew(version, Callback, IntPtr.Zero);

        Assert.That(context.IsNull, Is.False);
        return;

        static void* Callback(byte* name, void* userData) => null;
    }

    [Test]
    public void ContextCreateMetalNew_ShouldSucceedOnMac()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Assert.Ignore("Metal context creation is only tested on macOS.");

        using var context = Impeller.ContextCreateMetalNew(Impeller.GetVersion());
        Assert.That(context.IsNull, Is.False);
    }

    [Test]
    public unsafe void TextureCreateWithContents_ShouldSucceed()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Assert.Ignore("Texture creation test only runs on macOS.");

        using var context = Impeller.ContextCreateOpenGLESNew(
            Impeller.GetVersion(),
            (delegate*<byte*, void*, void*>)null,
            IntPtr.Zero);
        Assert.That(context.IsNull, Is.False);

        var descriptor = new ImpellerTextureDescriptor
        {
            PixelFormat = ImpellerPixelFormat.PixelFormatRgba8888,
            Size = new ImpellerISize { Width = 64, Height = 64 },
            MipCount = 1
        };

        var data = new byte[64 * 64 * 4];
        fixed (byte* pData = data)
        {
            var mapping = new ImpellerMapping
            {
                Data = pData,
                Length = (ulong)data.Length,
                OnRelease = null
            };
            using var texture = Impeller.TextureCreateWithContentsNew(context, descriptor, mapping, IntPtr.Zero);
            Assert.That(texture.IsNull, Is.False);
        }
    }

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

    // ────────────────────────────────────────────────────────────
    // PathBuilder / Path
    // ────────────────────────────────────────────────────────────

    [Test]
    public void PathBuilderNew_ShouldReturnNonNull()
    {
        using var builder = Impeller.PathBuilderNew();
        Assert.That(builder.IsNull, Is.False);
    }

    [Test]
    public void PathBuilder_BuildPath_ShouldReturnValidPath()
    {
        using var builder = Impeller.PathBuilderNew();
        builder.MoveTo(new ImpellerPoint(10, 20));
        builder.LineTo(new ImpellerPoint(30, 40));
        builder.AddRect(new ImpellerRect(0, 0, 100, 100));

        using var path = builder.CopyPathNew(ImpellerFillType.FillTypeNonZero);
        Assert.That(path.IsNull, Is.False);

        ImpellerRect bounds = default;
        Impeller.PathGetBounds(path, ref bounds);
        Assert.That(bounds.Width, Is.GreaterThan(0));
    }

    [Test]
    public void PathBuilder_CubicAndQuad_ShouldNotThrow()
    {
        using var builder = Impeller.PathBuilderNew();
        builder.MoveTo(new ImpellerPoint(0));
        builder.CubicCurveTo(new ImpellerPoint(10), new ImpellerPoint(20, 10), new ImpellerPoint(30, 30));
        builder.QuadraticCurveTo(new ImpellerPoint(40, 40), new ImpellerPoint(50, 50));
        builder.Close();

        using var path = builder.CopyPathNew(ImpellerFillType.FillTypeNonZero);
        Assert.That(path.IsNull, Is.False);
    }

    [Test]
    public void PathBuilder_AddOval_ShouldReturnPathWithBounds()
    {
        using var builder = Impeller.PathBuilderNew();
        builder.AddOval(new ImpellerRect(0, 0, 100, 50));

        using var path = builder.CopyPathNew(ImpellerFillType.FillTypeNonZero);
        Assert.That(path.IsNull, Is.False);

        ImpellerRect bounds = default;
        Impeller.PathGetBounds(path, ref bounds);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(bounds.Width, Is.GreaterThan(0));
            Assert.That(bounds.Height, Is.GreaterThan(0));
        }
    }

    [Test]
    public void PathBuilder_AddRoundedRect_ShouldReturnPathWithBounds()
    {
        using var builder = Impeller.PathBuilderNew();
        var radii = default(ImpellerRoundingRadii);
        builder.AddRoundedRect(new ImpellerRect(0, 0, 100, 100), radii);

        using var path = builder.CopyPathNew(ImpellerFillType.FillTypeNonZero);
        Assert.That(path.IsNull, Is.False);

        ImpellerRect bounds = default;
        Impeller.PathGetBounds(path, ref bounds);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(bounds.Width, Is.GreaterThan(0));
            Assert.That(bounds.Height, Is.GreaterThan(0));
        }
    }

    [Test]
    public void PathBuilder_AddArc_ShouldReturnPathWithBounds()
    {
        using var builder = Impeller.PathBuilderNew();
        builder.AddArc(new ImpellerRect(0, 0, 100, 100), 0, 180);

        using var path = builder.CopyPathNew(ImpellerFillType.FillTypeNonZero);
        Assert.That(path.IsNull, Is.False);
    }

    // ────────────────────────────────────────────────────────────
    // DisplayListBuilder
    // ────────────────────────────────────────────────────────────

    [Test]
    public void DisplayListBuilder_BasicOperations_ShouldNotThrow()
    {
        using var builder = Impeller.DisplayListBuilderNew(null);
        builder.Save();
        builder.Translate(10, 20);
        builder.Rotate(45);
        builder.Scale(1.5f, 1.5f);

        using var paint = Impeller.PaintNew();
        builder.DrawRect(new ImpellerRect(0, 0, 100, 100), paint);
        builder.Restore();

        using var displayList = Impeller.DisplayListBuilderCreateDisplayListNew(builder);
        Assert.That(displayList.IsNull, Is.False);
    }

    [Test]
    public void DisplayListBuilder_ClipOperations_ShouldNotThrow()
    {
        using var builder = Impeller.DisplayListBuilderNew(null);
        builder.ClipRect(new ImpellerRect(0, 0, 200, 200), ImpellerClipOperation.ClipOperationIntersect);

        using var paint = Impeller.PaintNew();
        builder.DrawPaint(paint);
        builder.Restore();
    }

    [Test]
    public void DisplayListBuilder_DrawOval_ShouldNotThrow()
    {
        using var builder = Impeller.DisplayListBuilderNew(null);
        using var paint = Impeller.PaintNew();
        builder.DrawOval(new ImpellerRect(25, 25, 75, 75), paint);

        using var displayList = Impeller.DisplayListBuilderCreateDisplayListNew(builder);
        Assert.That(displayList.IsNull, Is.False);
    }

    [Test]
    public void DisplayListBuilder_DrawPath_ShouldNotThrow()
    {
        using var builder = Impeller.DisplayListBuilderNew(null);
        using var paint = Impeller.PaintNew();

        using var pathBuilder = Impeller.PathBuilderNew();
        pathBuilder.AddRect(new ImpellerRect(0, 0, 100, 100));
        using var path = pathBuilder.CopyPathNew(ImpellerFillType.FillTypeNonZero);

        builder.DrawPath(path, paint);

        using var displayList = Impeller.DisplayListBuilderCreateDisplayListNew(builder);
        Assert.That(displayList.IsNull, Is.False);
    }

    [Test]
    public void DisplayListBuilder_TranslateRotateScale_ShouldNotThrow()
    {
        using var builder = Impeller.DisplayListBuilderNew(null);
        builder.Translate(1, 2);
        builder.Rotate(90);
        builder.Scale(2, 2);
        builder.Save();
        builder.Restore();

        using var displayList = Impeller.DisplayListBuilderCreateDisplayListNew(builder);
        Assert.That(displayList.IsNull, Is.False);
    }

    // ────────────────────────────────────────────────────────────
    // Typography / Paragraph
    // ────────────────────────────────────────────────────────────

    [Test]
    public void ParagraphStyle_SetFontWeightAndAlign_ShouldNotThrow()
    {
        using var style = Impeller.ParagraphStyleNew();
        style.SetFontSize(14);
        style.SetTextAlignment(ImpellerTextAlignment.TextAlignmentCenter);
    }

    [Test]
    public unsafe void ParagraphBuilder_BuildParagraph_ShouldReturnNonNull()
    {
        using var typoContext = Impeller.TypographyContextNew();
        Assert.That(typoContext.IsNull, Is.False);

        using var paragraphBuilder = Impeller.ParagraphBuilderNew(typoContext);
        Assert.That(paragraphBuilder.IsNull, Is.False);

        using var style = Impeller.ParagraphStyleNew();
        style.SetFontSize(16);
        paragraphBuilder.PushStyle(style);

        var text = "Hello"u8;
        fixed (byte* pText = text)
            paragraphBuilder.AddText(pText, 5);

        paragraphBuilder.PopStyle();

        using var paragraph = Impeller.ParagraphBuilderBuildParagraphNew(paragraphBuilder, 200);
        Assert.That(paragraph.IsNull, Is.False);

        var height = Impeller.ParagraphGetHeight(paragraph);
        Assert.That(height, Is.GreaterThan(0));
    }

    [Test]
    public unsafe void ParagraphBuilder_MultipleTextRuns_ShouldBuildParagraph()
    {
        using var typoContext = Impeller.TypographyContextNew();
        using var paragraphBuilder = Impeller.ParagraphBuilderNew(typoContext);

        using var style = Impeller.ParagraphStyleNew();
        style.SetFontSize(16);
        paragraphBuilder.PushStyle(style);

        var t1 = "Hello "u8;
        var t2 = "World"u8;
        fixed (byte* p1 = t1) paragraphBuilder.AddText(p1, 6);
        fixed (byte* p2 = t2) paragraphBuilder.AddText(p2, 5);

        paragraphBuilder.PopStyle();

        using var paragraph = Impeller.ParagraphBuilderBuildParagraphNew(paragraphBuilder, 300);
        Assert.That(paragraph.IsNull, Is.False);

        var height = Impeller.ParagraphGetHeight(paragraph);
        Assert.That(height, Is.GreaterThan(0));
    }

    [Test]
    public unsafe void Paragraph_GetMaxWidth_ShouldBePositiveAfterBuild()
    {
        using var typoContext = Impeller.TypographyContextNew();
        using var paragraphBuilder = Impeller.ParagraphBuilderNew(typoContext);

        using var style = Impeller.ParagraphStyleNew();
        style.SetFontSize(12);
        paragraphBuilder.PushStyle(style);

        var text = "Sample"u8;
        fixed (byte* pText = text)
            paragraphBuilder.AddText(pText, 6);
        paragraphBuilder.PopStyle();

        using var paragraph = Impeller.ParagraphBuilderBuildParagraphNew(paragraphBuilder, 200);
        var width = Impeller.ParagraphGetMaxWidth(paragraph);
        Assert.That(width, Is.GreaterThanOrEqualTo(0));
    }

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

    // ────────────────────────────────────────────────────────────
    // Idempotent Dispose (regression tests for Handle = default patch)
    // ────────────────────────────────────────────────────────────

    [Test]
    public void Context_Dispose_IsIdempotent()
    {
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Assert.Ignore("Metal context is only available on macOS.");

        var context = Impeller.ContextCreateMetalNew(Impeller.GetVersion());
        Assert.That(context.IsNull, Is.False);

        context.Dispose();
        Assert.That(context.IsNull, Is.True, "IsNull should be true after Dispose (Handle should be zeroed).");

        Assert.DoesNotThrow(() => context.Dispose());
    }

    [Test]
    public void Paint_Dispose_IsIdempotent()
    {
        var paint = Impeller.PaintNew();
        Assert.That(paint.IsNull, Is.False);

        paint.Dispose();
        Assert.That(paint.IsNull, Is.True, "IsNull should be true after Dispose (Handle should be zeroed).");

        Assert.DoesNotThrow(() => paint.Dispose());
    }

    [Test]
    public void PathBuilder_Dispose_IsIdempotent()
    {
        var builder = Impeller.PathBuilderNew();
        Assert.That(builder.IsNull, Is.False);

        builder.Dispose();
        Assert.That(builder.IsNull, Is.True);

        Assert.DoesNotThrow(() => builder.Dispose());
    }

    [Test]
    public void DisplayListBuilder_Dispose_IsIdempotent()
    {
        var builder = Impeller.DisplayListBuilderNew(null);
        Assert.That(builder.IsNull, Is.False);

        builder.Dispose();
        Assert.That(builder.IsNull, Is.True);

        Assert.DoesNotThrow(() => builder.Dispose());
    }

    // ────────────────────────────────────────────────────────────
    // Memory / leak sanity checks
    // ────────────────────────────────────────────────────────────

    [Test]
    public void ManyPaints_ShouldNotLeakMemory()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var initialMemory = GC.GetTotalMemory(true);

        const int count = 1000;
        for (var i = 0; i < count; i++)
        {
            using var paint = Impeller.PaintNew();
            paint.SetColor(new ImpellerColor { Red = 0.5f, Green = 0.5f, Blue = 0.5f, Alpha = 1 });
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var finalMemory = GC.GetTotalMemory(true);

        var diff = finalMemory - initialMemory;
        Assert.That(diff, Is.LessThan(1024 * 1024), $"Memory grew by {diff} bytes.");
    }

    [Test]
    public void ManyPaths_ShouldNotLeakMemory()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var initialMemory = GC.GetTotalMemory(true);

        const int count = 500;
        for (var i = 0; i < count; i++)
        {
            using var builder = Impeller.PathBuilderNew();
            builder.AddRect(new ImpellerRect(0, 0, 10, 10));
            using var path = builder.CopyPathNew(ImpellerFillType.FillTypeNonZero);
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var finalMemory = GC.GetTotalMemory(true);

        var diff = finalMemory - initialMemory;
        Assert.That(diff, Is.LessThan(2 * 1024 * 1024), $"Memory grew by {diff} bytes.");
    }

    [Test]
    public void ManyColorFilters_ShouldNotLeakMemory()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var initialMemory = GC.GetTotalMemory(true);

        var color = new ImpellerColor { Red = 1f, Green = 0, Blue = 0, Alpha = 1f };
        for (var i = 0; i < 500; i++)
        {
            using var filter = Impeller.ColorFilterCreateBlendNew(color, ImpellerBlendMode.BlendModeSourceOver);
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        var finalMemory = GC.GetTotalMemory(true);

        var diff = finalMemory - initialMemory;
        Assert.That(diff, Is.LessThan(2 * 1024 * 1024), $"Memory grew by {diff} bytes.");
    }
}