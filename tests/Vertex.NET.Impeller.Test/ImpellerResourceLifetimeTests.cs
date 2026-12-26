using System.Runtime.InteropServices;

namespace Vertex.NET.Impeller.Test;

public class ImpellerResourceLifetimeTests
{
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
}
