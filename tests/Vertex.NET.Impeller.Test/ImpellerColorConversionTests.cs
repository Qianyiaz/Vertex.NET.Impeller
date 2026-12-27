namespace Vertex.NET.Impeller.Test;

public class ImpellerColorConversionTests
{
    [TestCase("#123", 0xFF112233u)]
    [TestCase(" #abc ", 0xFFAABBCCu)]
    [TestCase("#8F0A", 0x88FF00AAu)]
    [TestCase("#123456", 0xFF123456u)]
    [TestCase("#80402010", 0x80402010u)]
    public void FromHex_ShouldParseSupportedFormats(string hex, uint expectedArgb)
    {
        var color = ImpellerColor.FromHex(hex);

        Assert.That(color.ToArgb(), Is.EqualTo(expectedArgb));
    }

    [Test]
    public void PackedColorConversions_ShouldRoundTripBothChannelOrders()
    {
        const uint argb = 0x7F12ABEF;
        const uint rgba = 0x12ABEF7F;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ImpellerColor.FromArgb(argb).ToArgb(), Is.EqualTo(argb));
            Assert.That(ImpellerColor.FromRgba(rgba).ToRgba(), Is.EqualTo(rgba));
        }
    }

    [Test]
    public void FromHex_InvalidDigit_ShouldThrowFormatException()
    {
        Assert.Throws<FormatException>(() => ImpellerColor.FromHex("#12XZ89"));
    }

    [Test]
    public void FromHex_UnsupportedLength_ShouldThrowFormatException()
    {
        Assert.Throws<FormatException>(() => ImpellerColor.FromHex("#12345"));
    }

    [Test]
    public void FromHex_NullOrWhitespace_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentNullException>(() => ImpellerColor.FromHex(null!));
        Assert.Throws<ArgumentException>(() => ImpellerColor.FromHex("   "));
    }
}
