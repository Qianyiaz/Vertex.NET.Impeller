namespace Vertex.NET.Impeller.Test;

public class ImpellerValueTypeTests
{
    [Test]
    public void PointAndRectConstructors_ShouldSetCoordinatesAndDimensions()
    {
        var point = new ImpellerPoint(12.5f, -3f);
        var rect = new ImpellerRect(1, 2, 30, 40);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(point.X, Is.EqualTo(12.5f));
            Assert.That(point.Y, Is.EqualTo(-3f));
            Assert.That(rect.X, Is.EqualTo(1));
            Assert.That(rect.Y, Is.EqualTo(2));
            Assert.That(rect.Width, Is.EqualTo(30));
            Assert.That(rect.Height, Is.EqualTo(40));
        }
    }

    [Test]
    public void Sizes_ShouldPreserveFloatingPointAndIntegerDimensions()
    {
        var size = new ImpellerSize(1920.5f, 1080.25f);
        var integerSize = new ImpellerISize(1920, 1080);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(size.Width, Is.EqualTo(1920.5f));
            Assert.That(size.Height, Is.EqualTo(1080.25f));
            Assert.That(integerSize.Width, Is.EqualTo(1920));
            Assert.That(integerSize.Height, Is.EqualTo(1080));
        }
    }

    [Test]
    public void ValueTypes_DefaultToZeroInitializedFields()
    {
        var point = default(ImpellerPoint);
        var rect = default(ImpellerRect);
        var size = default(ImpellerSize);
        var integerSize = default(ImpellerISize);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(point.X, Is.Zero);
            Assert.That(point.Y, Is.Zero);
            Assert.That(rect.X, Is.Zero);
            Assert.That(rect.Y, Is.Zero);
            Assert.That(rect.Width, Is.Zero);
            Assert.That(rect.Height, Is.Zero);
            Assert.That(size.Width, Is.Zero);
            Assert.That(size.Height, Is.Zero);
            Assert.That(integerSize.Width, Is.Zero);
            Assert.That(integerSize.Height, Is.Zero);
        }
    }
}
