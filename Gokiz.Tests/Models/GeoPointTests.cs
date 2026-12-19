using Gokiz.Core.Models;

namespace Gokiz.Tests.Models;

[TestFixture]
public class GeoPointTests
{
    [Test]
    public void Equals_SameCoordinates_ReturnsTrue()
    {
        // Arrange
        var first = new GeoPoint(39.9, 32.8);
        var second = new GeoPoint(39.9, 32.8);

        // Act
        var areEqual = first.Equals(second);

        // Assert
        Assert.That(areEqual, Is.EqualTo(true));
    }

    [Test]
    public void Equals_DifferentCoordinates_ReturnsFalse()
    {
        // Arrange
        var first = new GeoPoint(39.9, 32.8);
        var second = new GeoPoint(41.0, 29.0);

        // Act
        var areEqual = first.Equals(second);

        // Assert
        Assert.That(areEqual, Is.EqualTo(false));
    }
}
