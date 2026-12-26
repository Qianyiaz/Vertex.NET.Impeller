namespace Vertex.NET.Impeller.Test;

public class ImpellerResourceStressTests
{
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
