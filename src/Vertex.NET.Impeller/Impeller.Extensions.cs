using System;
using System.Text;

namespace Vertex.NET.Impeller;

/// <summary>
///     Static convenience wrappers for <see cref="Impeller" />. These sit on top
///     of the generated native wrappers and fill in common ergonomic gaps:
///     UTF-8 string encoding, direct struct returns instead of <c>out</c>/<c>ref</c>,
///     and nullable/try patterns for APIs that can fail.
/// </summary>
public static partial class Impeller
{
    #region Text conveniences

    extension(ImpellerParagraphBuilder builder)
    {
        /// <summary>
        ///     Appends a UTF-8 encoded string to the paragraph builder. Byte length is
        ///     computed automatically; no trailing NUL is written.
        /// </summary>
        /// <param name="text">The text to append. <c>null</c> or empty is a no-op.</param>
        public unsafe void AddText(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            var bytes = Encoding.UTF8.GetBytes(text);
            fixed (byte* p = bytes)
                ParagraphBuilderAddTextNative(builder, p, (uint)bytes.Length);
        }

        /// <summary>
        ///     Appends UTF-8 encoded bytes to the paragraph builder.
        /// </summary>
        public unsafe void AddText(ReadOnlySpan<byte> data)
        {
            if (data.IsEmpty) return;
            fixed (byte* p = data)
            {
                ParagraphBuilderAddTextNative(builder, p, (uint)data.Length);
            }
        }
    }

    #endregion

    #region Struct-return conveniences

    extension(ImpellerDisplayListBuilder builder)
    {
        /// <summary>Returns the current transform of the display list builder.</summary>
        public unsafe ImpellerMatrix GetTransform()
        {
            ImpellerMatrix transform;
            DisplayListBuilderGetTransformNative(builder, &transform);
            return transform;
        }
    }

    extension(ImpellerParagraph paragraph)
    {
        /// <summary>Returns the word boundary at the given code-unit index.</summary>
        public unsafe ImpellerRange GetWordBoundary(nuint codeUnitIndex)
        {
            ImpellerRange range;
            ParagraphGetWordBoundaryNative(paragraph, codeUnitIndex, &range);
            return range;
        }
    }

    extension(ImpellerPath path)
    {
        /// <summary>Returns the bounding rect of the path.</summary>
        public unsafe ImpellerRect GetBounds()
        {
            ImpellerRect bounds;
            PathGetBoundsNative(path, &bounds);
            return bounds;
        }
    }

    extension(ImpellerGlyphRun glyphRun)
    {
        /// <summary>Returns the bounding rect of the glyph run.</summary>
        public unsafe ImpellerRect GetBounds()
        {
            ImpellerRect bounds;
            GlyphRunGetBoundsNative(glyphRun, &bounds);
            return bounds;
        }
    }

    extension(ImpellerGlyphInfo glyphInfo)
    {
        /// <summary>Returns the grapheme cluster bounds of the glyph info.</summary>
        public unsafe ImpellerRect GetGraphemeClusterBounds()
        {
            ImpellerRect bounds;
            GlyphInfoGetGraphemeClusterBoundsNative(glyphInfo, &bounds);
            return bounds;
        }
    }

    #endregion

    #region Context conveniences

    extension(ImpellerContext context)
    {
        /// <summary>
        ///     Attempts to read Vulkan-specific info from the context.
        /// </summary>
        /// <param name="info">
        ///     Receives the Vulkan info when the method returns <c>true</c>;
        ///     otherwise the default value.
        /// </param>
        /// <returns><c>true</c> if the info was retrieved; <c>false</c> otherwise.</returns>
        public unsafe bool TryGetVulkanInfo(out ImpellerContextVulkanInfo info)
        {
            ImpellerContextVulkanInfo temp = default;
            var ok = ContextGetVulkanInfoNative(context, &temp) != 0;
            info = ok ? temp : default;
            return ok;
        }

        /// <summary>Creates a color source from a fragment program and managed input spans.</summary>
        public unsafe ImpellerColorSource CreateFragmentProgramColorSource(
            ImpellerFragmentProgram fragmentProgram,
            ReadOnlySpan<ImpellerTexture> samplers,
            ReadOnlySpan<byte> data)
        {
            fixed (ImpellerTexture* samplerPointer = samplers)
            fixed (byte* dataPointer = data)
            {
                return ColorSourceCreateFragmentProgramNewNative(
                    context, fragmentProgram, samplerPointer, (nuint)samplers.Length, dataPointer, (nuint)data.Length);
            }
        }

        /// <summary>Creates an image filter from a fragment program and managed input spans.</summary>
        public unsafe ImpellerImageFilter CreateFragmentProgramImageFilter(
            ImpellerFragmentProgram fragmentProgram,
            ReadOnlySpan<ImpellerTexture> samplers,
            ReadOnlySpan<byte> data)
        {
            fixed (ImpellerTexture* samplerPointer = samplers)
            fixed (byte* dataPointer = data)
            {
                return ImageFilterCreateFragmentProgramNewNative(
                    context, fragmentProgram, samplerPointer, (nuint)samplers.Length, dataPointer, (nuint)data.Length);
            }
        }
    }

    #endregion

    #region Gradient conveniences

    /// <summary>Creates a linear gradient from managed color and stop spans.</summary>
    public static unsafe ImpellerColorSource CreateLinearGradient(
        ImpellerPoint startPoint,
        ImpellerPoint endPoint,
        ReadOnlySpan<ImpellerColor> colors,
        ReadOnlySpan<float> stops,
        ImpellerTileMode tileMode,
        ImpellerMatrix? transformation = null)
    {
        var transform = transformation.GetValueOrDefault();
        var transformPointer = transformation.HasValue ? &transform : null;
        fixed (ImpellerColor* colorPointer = colors)
        fixed (float* stopPointer = stops)
        {
            return ColorSourceCreateLinearGradientNewNative(
                &startPoint, &endPoint, (uint)colors.Length, colorPointer, stopPointer, tileMode, transformPointer);
        }
    }

    /// <summary>Creates a radial gradient from managed color and stop spans.</summary>
    public static unsafe ImpellerColorSource CreateRadialGradient(
        ImpellerPoint center,
        float radius,
        ReadOnlySpan<ImpellerColor> colors,
        ReadOnlySpan<float> stops,
        ImpellerTileMode tileMode,
        ImpellerMatrix? transformation = null)
    {
        var transform = transformation.GetValueOrDefault();
        var transformPointer = transformation.HasValue ? &transform : null;
        fixed (ImpellerColor* colorPointer = colors)
        fixed (float* stopPointer = stops)
        {
            return ColorSourceCreateRadialGradientNewNative(
                &center, radius, (uint)colors.Length, colorPointer, stopPointer, tileMode, transformPointer);
        }
    }

    /// <summary>Creates a conical gradient from managed color and stop spans.</summary>
    public static unsafe ImpellerColorSource CreateConicalGradient(
        ImpellerPoint startCenter,
        float startRadius,
        ImpellerPoint endCenter,
        float endRadius,
        ReadOnlySpan<ImpellerColor> colors,
        ReadOnlySpan<float> stops,
        ImpellerTileMode tileMode,
        ImpellerMatrix? transformation = null)
    {
        var transform = transformation.GetValueOrDefault();
        var transformPointer = transformation.HasValue ? &transform : null;
        fixed (ImpellerColor* colorPointer = colors)
        fixed (float* stopPointer = stops)
        {
            return ColorSourceCreateConicalGradientNewNative(
                &startCenter, startRadius, &endCenter, endRadius,
                (uint)colors.Length, colorPointer, stopPointer, tileMode, transformPointer);
        }
    }

    /// <summary>Creates a sweep gradient from managed color and stop spans.</summary>
    public static unsafe ImpellerColorSource CreateSweepGradient(
        ImpellerPoint center,
        float start,
        float end,
        ReadOnlySpan<ImpellerColor> colors,
        ReadOnlySpan<float> stops,
        ImpellerTileMode tileMode,
        ImpellerMatrix? transformation = null)
    {
        var transform = transformation.GetValueOrDefault();
        var transformPointer = transformation.HasValue ? &transform : null;
        fixed (ImpellerColor* colorPointer = colors)
        fixed (float* stopPointer = stops)
        {
            return ColorSourceCreateSweepGradientNewNative(
                &center, start, end, (uint)colors.Length, colorPointer, stopPointer, tileMode, transformPointer);
        }
    }

    #endregion

    #region Glyph run conveniences

    extension(ImpellerTypeface typeface)
    {
        /// <summary>Creates a glyph run from managed glyph and position spans.</summary>
        public unsafe ImpellerGlyphRun CreateGlyphRun(
            float size,
            ReadOnlySpan<ushort> glyphs,
            ReadOnlySpan<ImpellerPoint> positions,
            ImpellerGlyphRunOptions? options = null)
        {
            if (glyphs.Length != positions.Length)
                throw new ArgumentException("glyphs and positions must have the same length.");

            var optionsValue = options.GetValueOrDefault();
            var optionsPointer = options.HasValue ? &optionsValue : null;
            fixed (ushort* glyphPointer = glyphs)
            fixed (ImpellerPoint* positionPointer = positions)
            {
                return GlyphRunNewNative(
                    typeface, size, optionsPointer, (uint)glyphs.Length, glyphPointer, positionPointer);
            }
        }
    }

    #endregion

    #region Typography conveniences

    extension(ImpellerTypographyContext context)
    {
        /// <summary>
        ///     Registers a font from a memory mapping. If <paramref name="familyNameAlias"/>
        ///     is <c>null</c>, the family name encoded in the font data is used.
        ///     The mapping must remain alive until the font is no longer needed.
        /// </summary>
        /// <returns><c>true</c> if the font was registered; <c>false</c> otherwise.</returns>
        public bool RegisterFont(in ImpellerMapping contents, string? familyNameAlias = null) =>
            TypographyContextRegisterFont(context, in contents, 0, familyNameAlias!);

        /// <summary>
        ///     Creates a typeface from the given font mapping. The mapping must
        ///     remain alive until the typeface is no longer needed (or, if it has a
        ///     release callback, until that callback is invoked).
        /// </summary>
        public ImpellerTypeface CreateTypeface(in ImpellerMapping contents, uint faceIndex = 0) =>
            TypefaceNew(in contents, 0, faceIndex);
    }

    #endregion
}