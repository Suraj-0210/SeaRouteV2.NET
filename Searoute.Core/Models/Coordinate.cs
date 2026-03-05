namespace Searoute.Core.Models;

/// <summary>
/// Represents a geographic coordinate with longitude and latitude.
/// </summary>
public readonly record struct Coordinate
{
    /// <summary>
    /// Longitude in decimal degrees (-180 to 180).
    /// </summary>
    public double Longitude { get; init; }

    /// <summary>
    /// Latitude in decimal degrees (-90 to 90).
    /// </summary>
    public double Latitude { get; init; }

    public Coordinate(double longitude, double latitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentOutOfRangeException(nameof(latitude), 
                "Latitude must be between -90 and 90 degrees.");

        Longitude = longitude;
        Latitude = latitude;
    }

    /// <summary>
    /// Normalizes longitude to the range -180 to 180.
    /// </summary>
    public static double NormalizeLongitude(double longitude)
    {
        return (longitude % 360 + 540) % 360 - 180;
    }

    /// <summary>
    /// Creates a coordinate with normalized longitude.
    /// </summary>
    public static Coordinate CreateNormalized(double longitude, double latitude)
    {
        return new Coordinate(NormalizeLongitude(longitude), latitude);
    }

    public void Deconstruct(out double longitude, out double latitude)
    {
        longitude = Longitude;
        latitude = Latitude;
    }

    public override string ToString() => $"({Longitude:F6}, {Latitude:F6})";
}
