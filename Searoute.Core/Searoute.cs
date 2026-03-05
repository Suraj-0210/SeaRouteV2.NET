using Searoute.Core.Models;

namespace Searoute.Core;

/// <summary>
/// Static facade for easy access to Searoute functionality.
/// </summary>
public static class SearouteClient
{
    /// <summary>
    /// Calculates the shortest sea route between two coordinates asynchronously.
    /// </summary>
    /// <param name="origin">Origin coordinate (longitude, latitude)</param>
    /// <param name="destination">Destination coordinate (longitude, latitude)</param>
    /// <param name="options">Optional route calculation options</param>
    /// <returns>Route result with path and metadata</returns>
    public static Task<RouteResult> CalculateRouteAsync(
        Coordinate origin,
        Coordinate destination,
        RouteOptions? options = null)
    {
        return SearouteService.Instance.CalculateRouteAsync(origin, destination, options);
    }

    /// <summary>
    /// Calculates the shortest sea route between two coordinates synchronously.
    /// </summary>
    public static RouteResult CalculateRoute(
        Coordinate origin,
        Coordinate destination,
        RouteOptions? options = null)
    {
        return SearouteService.Instance.CalculateRoute(origin, destination, options);
    }

    /// <summary>
    /// Calculates the shortest sea route using tuple coordinates.
    /// </summary>
    public static Task<RouteResult> CalculateRouteAsync(
        (double longitude, double latitude) origin,
        (double longitude, double latitude) destination,
        RouteOptions? options = null)
    {
        return CalculateRouteAsync(
            new Coordinate(origin.longitude, origin.latitude),
            new Coordinate(destination.longitude, destination.latitude),
            options);
    }

    /// <summary>
    /// Calculates the shortest sea route using tuple coordinates (synchronous).
    /// </summary>
    public static RouteResult CalculateRoute(
        (double longitude, double latitude) origin,
        (double longitude, double latitude) destination,
        RouteOptions? options = null)
    {
        return CalculateRoute(
            new Coordinate(origin.longitude, origin.latitude),
            new Coordinate(destination.longitude, destination.latitude),
            options);
    }
}
