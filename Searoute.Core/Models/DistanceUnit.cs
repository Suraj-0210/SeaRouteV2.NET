namespace Searoute.Core.Models;

/// <summary>
/// Supported distance units for route calculations.
/// </summary>
public enum DistanceUnit
{
    Kilometers,
    Meters,
    Miles,
    Feet,
    Inches,
    Degrees,
    Centimeters,
    Radians,
    Nautical,
    Yards,
    NauticalMiles
}

/// <summary>
/// Extension methods for distance unit conversions.
/// </summary>
public static class DistanceUnitExtensions
{
    private const double AvgEarthRadiusKm = 6371.0088;

    private static readonly Dictionary<DistanceUnit, double> ConversionFactors = new()
    {
        { DistanceUnit.Kilometers, 0.001 },
        { DistanceUnit.Meters, 1.0 },
        { DistanceUnit.Miles, 0.000621371192 },
        { DistanceUnit.Feet, 3.28084 },
        { DistanceUnit.Inches, 39.370 },
        { DistanceUnit.Degrees, 1.0 / 111325 },
        { DistanceUnit.Centimeters, 100 },
        { DistanceUnit.Radians, 1.0 / (AvgEarthRadiusKm * 1000) },
        { DistanceUnit.Nautical, 0.000539956803 },
        { DistanceUnit.Yards, 0.914411119 },
        { DistanceUnit.NauticalMiles, 0.00053995680345572 }
    };

    private static readonly Dictionary<DistanceUnit, double> SpeedCoefficients = new()
    {
        { DistanceUnit.Kilometers, 1.852 },
        { DistanceUnit.Meters, 1852 },
        { DistanceUnit.Miles, 1.15078 },
        { DistanceUnit.Feet, 6076.12 },
        { DistanceUnit.Inches, 72913.4 },
        { DistanceUnit.Degrees, 1.852 },
        { DistanceUnit.Centimeters, 185200 },
        { DistanceUnit.Radians, 1.852 },
        { DistanceUnit.Yards, 2025.37 },
        { DistanceUnit.Nautical, 1.0 },
        { DistanceUnit.NauticalMiles, 1.0 }
    };

    /// <summary>
    /// Converts meters to the specified unit.
    /// </summary>
    public static double FromMeters(this DistanceUnit unit, double meters)
    {
        return meters * ConversionFactors[unit];
    }

    /// <summary>
    /// Gets the speed coefficient for duration calculations.
    /// </summary>
    public static double GetSpeedCoefficient(this DistanceUnit unit)
    {
        return SpeedCoefficients.TryGetValue(unit, out var coef) ? coef : 1.0;
    }

    /// <summary>
    /// Converts unit enum to string representation.
    /// </summary>
    public static string ToShortString(this DistanceUnit unit) => unit switch
    {
        DistanceUnit.Kilometers => "km",
        DistanceUnit.Meters => "m",
        DistanceUnit.Miles => "mi",
        DistanceUnit.Feet => "ft",
        DistanceUnit.Inches => "in",
        DistanceUnit.Degrees => "deg",
        DistanceUnit.Centimeters => "cm",
        DistanceUnit.Radians => "rad",
        DistanceUnit.Nautical => "naut",
        DistanceUnit.Yards => "yd",
        DistanceUnit.NauticalMiles => "nm",
        _ => "km"
    };

    /// <summary>
    /// Parses a string to a distance unit.
    /// </summary>
    public static DistanceUnit Parse(string unit) => unit.ToLowerInvariant() switch
    {
        "km" => DistanceUnit.Kilometers,
        "m" => DistanceUnit.Meters,
        "mi" => DistanceUnit.Miles,
        "ft" => DistanceUnit.Feet,
        "in" => DistanceUnit.Inches,
        "deg" => DistanceUnit.Degrees,
        "cm" or "cen" => DistanceUnit.Centimeters,
        "rad" => DistanceUnit.Radians,
        "naut" => DistanceUnit.Nautical,
        "yd" => DistanceUnit.Yards,
        "nm" => DistanceUnit.NauticalMiles,
        _ => DistanceUnit.Kilometers
    };
}
