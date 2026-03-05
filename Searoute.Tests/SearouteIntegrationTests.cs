namespace Searoute.Tests;

using Searoute.Core;
using Searoute.Core.Models;
using Xunit;

public class SearouteIntegrationTests
{
    [Fact]
    public async Task CalculateRoute_BasicRoute_ReturnsValidResult()
    {
        // Arrange
        var origin = new Coordinate(0.3515625, 50.064191736659104);
        var destination = new Coordinate(117.421875, 39.36827914916014);

        // Act
        var route = await SearouteClient.CalculateRouteAsync(origin, destination);

        // Assert
        Assert.NotNull(route);
        Assert.NotNull(route.Coordinates);
        Assert.True(route.Coordinates.Count > 0);
        Assert.True(route.Properties.Length > 0);
        Assert.True(route.Properties.DurationHours > 0);
        Assert.Equal("km", route.Properties.Units);
    }

    [Fact]
    public async Task CalculateRoute_WithDifferentUnits_ReturnsCorrectUnits()
    {
        // Arrange
        var origin = new Coordinate(0, 50);
        var destination = new Coordinate(117, 39);
        var options = new RouteOptions { Units = DistanceUnit.Miles };

        // Act
        var route = await SearouteClient.CalculateRouteAsync(origin, destination, options);

        // Assert
        Assert.Equal("mi", route.Properties.Units);
        Assert.True(route.Properties.Length > 0);
    }

    [Fact]
    public async Task CalculateRoute_WithRestrictions_ReturnsValidRoute()
    {
        // Arrange
        var origin = new Coordinate(0, 50);
        var destination = new Coordinate(117, 39);
        var options = new RouteOptions
        {
            Restrictions = new[] { Passage.Northwest, Passage.Suez }
        };

        // Act
        var route = await SearouteClient.CalculateRouteAsync(origin, destination, options);

        // Assert
        Assert.NotNull(route);
        Assert.True(route.Coordinates.Count > 0);
    }

    [Fact]
    public void CalculateRoute_Synchronous_ReturnsValidResult()
    {
        // Arrange
        var origin = new Coordinate(0, 50);
        var destination = new Coordinate(117, 39);

        // Act
        var route = SearouteClient.CalculateRoute(origin, destination);

        // Assert
        Assert.NotNull(route);
        Assert.True(route.Coordinates.Count > 0);
        Assert.True(route.Properties.Length > 0);
    }
}
