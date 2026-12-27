namespace Vertex.NET.Impeller.Test;

public class ImpellerColorOperationsTests
{
    [Test]
    public void ByteChannels_ShouldClampAndRoundToByteRange()
    {
        var color = new ImpellerColor(-0.2f, 0.5f, 1.2f, 0.25f);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(color.R, Is.EqualTo(0));
            Assert.That(color.G, Is.EqualTo(128));
            Assert.That(color.B, Is.EqualTo(255));
            Assert.That(color.A, Is.EqualTo(64));
        }
    }

    [Test]
    public void WithChannelMethods_ShouldChangeOnlyRequestedChannel()
    {
        var original = new ImpellerColor(0.1f, 0.2f, 0.3f, 0.4f);

        var withRed = original.WithRed(0.8f);
        var withGreen = original.WithGreen(0.7f);
        var withBlue = original.WithBlue(0.6f);
        var withAlpha = original.WithAlpha(128);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(withRed.Red, Is.EqualTo(0.8f));
            Assert.That(withRed.Green, Is.EqualTo(original.Green));
            Assert.That(withRed.Blue, Is.EqualTo(original.Blue));
            Assert.That(withRed.Alpha, Is.EqualTo(original.Alpha));

            Assert.That(withGreen.Red, Is.EqualTo(original.Red));
            Assert.That(withGreen.Green, Is.EqualTo(0.7f));
            Assert.That(withGreen.Blue, Is.EqualTo(original.Blue));

            Assert.That(withBlue.Red, Is.EqualTo(original.Red));
            Assert.That(withBlue.Green, Is.EqualTo(original.Green));
            Assert.That(withBlue.Blue, Is.EqualTo(0.6f));

            Assert.That(withAlpha.Red, Is.EqualTo(original.Red));
            Assert.That(withAlpha.Green, Is.EqualTo(original.Green));
            Assert.That(withAlpha.Blue, Is.EqualTo(original.Blue));
            Assert.That(withAlpha.Alpha, Is.EqualTo(128f / 255f).Within(0.00001f));
            Assert.That(original.Red, Is.EqualTo(0.1f));
        }
    }

    [Test]
    public void Lerp_ShouldInterpolateAndClampInterpolationFactor()
    {
        var start = new ImpellerColor(0, 0.2f, 0.4f, 0.6f);
        var end = new ImpellerColor(1, 0.8f, 0.2f);

        var middle = ImpellerColor.Lerp(start, end, 0.5f);
        var beforeStart = ImpellerColor.Lerp(start, end, -1f);
        var afterEnd = start.LerpTo(end, 2f);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(middle.Red, Is.EqualTo(0.5f));
            Assert.That(middle.Green, Is.EqualTo(0.5f));
            Assert.That(middle.Blue, Is.EqualTo(0.3f));
            Assert.That(middle.Alpha, Is.EqualTo(0.3f));

            Assert.That(beforeStart.ToArgb(), Is.EqualTo(start.ToArgb()));
            Assert.That(afterEnd.ToArgb(), Is.EqualTo(end.ToArgb()));
        }
    }

    [Test]
    public void Premultiply_ShouldScaleRgbByAlphaAndPreserveAlpha()
    {
        var color = new ImpellerColor(0.8f, 0.4f, 0.2f, 0.25f);
        var premultiplied = color.Premultiply();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(premultiplied.Red, Is.EqualTo(0.2f));
            Assert.That(premultiplied.Green, Is.EqualTo(0.1f));
            Assert.That(premultiplied.Blue, Is.EqualTo(0.05f));
            Assert.That(premultiplied.Alpha, Is.EqualTo(color.Alpha));
        }
    }
}
