namespace Searoute.Core.Utilities;

using Searoute.Core.Models;

/// <summary>
/// Provides coordinate normalization for handling date line crossings.
/// </summary>
public static class CoordinateNormalizer
{
    /// <summary>
    /// Normalizes a coordinate based on the previous coordinate to handle date line crossings.
    /// </summary>
    /// <param name="previous">Previous coordinate in the path (or null for first point)</param>
    /// <param name="current">Current coordinate to normalize</param>
    /// <returns>Normalized coordinate</returns>
    public static Coordinate Normalize(Coordinate? previous, Coordinate current)
    {
        if (previous == null)
            return current;

        var (prevLon, prevLat) = previous.Value;
        var (currLon, currLat) = current;

        var lonDiff = prevLon - currLon;

        // Handle date line crossing
        if (lonDiff < -180)
        {
            currLon -= 360;
        }
        else if (lonDiff > 180)
        {
            currLon += 360;
        }

        return new Coordinate(currLon, currLat);
    }

    /// <summary>
    /// Normalizes a sequence of coordinates to handle date line crossings.
    /// </summary>
    public static IReadOnlyList<Coordinate> NormalizeSequence(IEnumerable<Coordinate> coordinates)
    {
        var result = new List<Coordinate>();
        Coordinate? previous = null;

        foreach (var coord in coordinates)
        {
            var normalized = Normalize(previous, coord);
            result.Add(normalized);
            previous = normalized;
        }

        return result;
    }
}
