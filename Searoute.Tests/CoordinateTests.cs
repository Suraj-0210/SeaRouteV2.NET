namespace Searoute.Tests;

using Searoute.Core.Models;
using Xunit;

public class CoordinateTests
{
    [Fact]
    public void Constructor_ValidCoordinates_CreatesCoordinate()
    {
        // Arrange & Act
        var coord = new Coordinate(10.5, 45.3);

        // Assert
        Assert.Equal(10.5, coord.Longitude);
        Assert.Equal(45.3, coord.Latitude);
    }

    [Fact]
    public void Constructor_InvalidLatitude_ThrowsException()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Coordinate(10.5, 95.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Coordinate(10.5, -95.0));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-180, -180)]
    [InlineData(200, -160)]
    [InlineData(-200, 160)]
    [InlineData(540, -180)]
    public void NormalizeLongitude_VariousInputs_ReturnsNormalizedValue(double input, double expected)
    {
        // Act
        var result = Coordinate.NormalizeLongitude(input);

        // Assert
        Assert.Equal(expected, result, precision: 6);
    }

    [Fact]
    public void NormalizeLongitude_180_ReturnsValidValue()
    {
        // 180 and -180 are equivalent on the date line
        var result = Coordinate.NormalizeLongitude(180);
        Assert.True(Math.Abs(result) == 180);
    }

    [Fact]
    public void Deconstruct_ReturnsLongitudeAndLatitude()
    {
        // Arrange
        var coord = new Coordinate(10.5, 45.3);

        // Act
        var (lon, lat) = coord;

        // Assert
        Assert.Equal(10.5, lon);
        Assert.Equal(45.3, lat);
    }
}
