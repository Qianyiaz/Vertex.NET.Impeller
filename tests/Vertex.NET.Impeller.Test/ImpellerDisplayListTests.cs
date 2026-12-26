namespace Vertex.NET.Impeller.Test;

public class ImpellerDisplayListTests
{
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
    public void DisplayListBuilder_DrawLine_ShouldCreateDisplayList()
    {
        using var builder = Impeller.DisplayListBuilderNew(null);
        using var paint = Impeller.PaintNew();
        builder.DrawLine(new ImpellerPoint(5, 10), new ImpellerPoint(50, 60), paint);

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
}
