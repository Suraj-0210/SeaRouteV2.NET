namespace Searoute.Tests;

using Searoute.Core.Models;
using Searoute.Core.Utilities;
using Xunit;

public class DistanceCalculatorTests
{
    [Fact]
    public void Calculate_SamePoint_ReturnsZero()
    {
        // Arrange
        var coord = new Coordinate(0, 0);

        // Act
        var distance = DistanceCalculator.Calculate(coord, coord);

        // Assert
        Assert.Equal(0, distance, precision: 1);
    }

    [Fact]
    public void Calculate_KnownDistance_ReturnsExpectedValue()
    {
        // Arrange - London to Paris (approximately 344 km)
        var london = new Coordinate(-0.1278, 51.5074);
        var paris = new Coordinate(2.3522, 48.8566);

        // Act
        var distance = DistanceCalculator.Calculate(london, paris, DistanceUnit.Kilometers);

        // Assert - Allow 10km tolerance
        Assert.InRange(distance, 334, 354);
    }

    [Fact]
    public void CalculatePathLength_EmptyPath_ReturnsZero()
    {
        // Arrange
        var path = new List<Coordinate>();

        // Act
        var length = DistanceCalculator.CalculatePathLength(path);

        // Assert
        Assert.Equal(0, length);
    }

    [Fact]
    public void CalculatePathLength_MultiplePoints_ReturnsTotalDistance()
    {
        // Arrange
        var path = new List<Coordinate>
        {
            new Coordinate(0, 0),
            new Coordinate(1, 0),
            new Coordinate(1, 1)
        };

        // Act
        var length = DistanceCalculator.CalculatePathLength(path);

        // Assert
        Assert.True(length > 0);
    }

    [Fact]
    public void CalculateDuration_ValidInputs_ReturnsExpectedDuration()
    {
        // Arrange
        var speedKnots = 24.0;
        var distanceKm = 1000.0;

        // Act
        var duration = DistanceCalculator.CalculateDuration(speedKnots, distanceKm, DistanceUnit.Kilometers);

        // Assert
        Assert.True(duration > 0);
    }
}
