namespace Searoute.Core.Models;

/// <summary>
/// Result of a route calculation containing the path and metadata.
/// </summary>
public sealed class RouteResult
{
    /// <summary>
    /// The calculated route as a sequence of coordinates.
    /// </summary>
    public required IReadOnlyList<Coordinate> Coordinates { get; init; }

    /// <summary>
    /// Route properties including distance, duration, and optional port information.
    /// </summary>
    public required RouteProperties Properties { get; init; }

    /// <summary>
    /// GeoJSON type identifier.
    /// </summary>
    public string Type => "Feature";

    /// <summary>
    /// GeoJSON geometry type.
    /// </summary>
    public string GeometryType => "LineString";
}

/// <summary>
/// Properties associated with a calculated route.
/// </summary>
public sealed class RouteProperties
{
    /// <summary>
    /// Total length of the route in the specified units.
    /// </summary>
    public required double Length { get; init; }

    /// <summary>
    /// Unit of measurement for the length.
    /// </summary>
    public required string Units { get; init; }

    /// <summary>
    /// Estimated duration in hours based on vessel speed.
    /// </summary>
    public required double DurationHours { get; init; }

    /// <summary>
    /// Port of loading information (if IncludePorts was true).
    /// </summary>
    public PortInfo? PortOrigin { get; init; }

    /// <summary>
    /// Port of discharge information (if IncludePorts was true).
    /// </summary>
    public PortInfo? PortDestination { get; init; }

    /// <summary>
    /// List of passages traversed during the route (if ReturnPassages was true).
    /// </summary>
    public IReadOnlyList<string>? TraversedPassages { get; init; }
}

/// <summary>
/// Information about a port.
/// </summary>
public sealed class PortInfo
{
    /// <summary>
    /// Port code (e.g., "USNYC" for New York).
    /// </summary>
    public required string Port { get; init; }

    /// <summary>
    /// Port name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Country name.
    /// </summary>
    public required string Country { get; init; }

    /// <summary>
    /// Port coordinate.
    /// </summary>
    public required Coordinate Coordinate { get; init; }

    /// <summary>
    /// Whether this is a terminal port.
    /// </summary>
    public bool? IsTerminal { get; init; }
}
