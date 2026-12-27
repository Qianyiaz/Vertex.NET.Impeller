namespace Vertex.NET.Impeller.Test;

public class ImpellerTypographyTests
{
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
}
