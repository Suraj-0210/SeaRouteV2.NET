namespace Searoute.Core.Utilities;

using Searoute.Core.Models;

/// <summary>
/// Provides distance calculation methods using the Haversine formula.
/// </summary>
public static class DistanceCalculator
{
    private const double AvgEarthRadiusMeters = 6371008.8;

    /// <summary>
    /// Calculates the great circle distance between two coordinates using the Haversine formula.
    /// </summary>
    /// <param name="from">Starting coordinate</param>
    /// <param name="to">Ending coordinate</param>
    /// <param name="unit">Unit of measurement for the result</param>
    /// <returns>Distance in the specified unit</returns>
    public static double Calculate(Coordinate from, Coordinate to, DistanceUnit unit = DistanceUnit.Kilometers)
    {
        var distanceMeters = CalculateInMeters(from, to);
        return unit.FromMeters(distanceMeters);
    }

    /// <summary>
    /// Calculates the distance in meters between two coordinates.
    /// </summary>
    public static double CalculateInMeters(Coordinate from, Coordinate to)
    {
        var dLat = ToRadians(to.Latitude - from.Latitude);
        var dLon = ToRadians(to.Longitude - from.Longitude);

        var lat1 = ToRadians(from.Latitude);
        var lat2 = ToRadians(to.Latitude);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2) * Math.Cos(lat1) * Math.Cos(lat2);
        
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return c * AvgEarthRadiusMeters;
    }

    /// <summary>
    /// Calculates the total length of a path (sequence of coordinates).
    /// </summary>
    public static double CalculatePathLength(
        IReadOnlyList<Coordinate> path,
        DistanceUnit unit = DistanceUnit.Kilometers)
    {
        if (path == null || path.Count < 2)
            return 0;

        var totalDistance = 0.0;
        
        for (var i = 0; i < path.Count - 1; i++)
        {
            totalDistance += Calculate(path[i], path[i + 1], unit);
        }

        return totalDistance;
    }

    /// <summary>
    /// Calculates the duration in hours based on distance and speed.
    /// </summary>
    /// <param name="speedKnots">Speed in knots</param>
    /// <param name="distance">Distance in the specified unit</param>
    /// <param name="unit">Unit of the distance</param>
    /// <returns>Duration in hours</returns>
    public static double CalculateDuration(double speedKnots, double distance, DistanceUnit unit)
    {
        if (speedKnots <= 0)
            return 0;

        var speedInUnit = speedKnots * unit.GetSpeedCoefficient();
        return distance / speedInUnit;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
