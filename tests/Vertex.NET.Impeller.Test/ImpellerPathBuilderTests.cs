namespace Vertex.NET.Impeller.Test;

public class ImpellerPathBuilderTests
{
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
    public void PathBuilder_AddRect_ShouldPreserveExactBounds()
    {
        using var builder = Impeller.PathBuilderNew();
        builder.AddRect(new ImpellerRect(12, 24, 80, 48));

        using var path = builder.CopyPathNew(ImpellerFillType.FillTypeNonZero);
        ImpellerRect bounds = default;
        Impeller.PathGetBounds(path, ref bounds);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(bounds.X, Is.EqualTo(12));
            Assert.That(bounds.Y, Is.EqualTo(24));
            Assert.That(bounds.Width, Is.EqualTo(80));
            Assert.That(bounds.Height, Is.EqualTo(48));
        }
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
}
