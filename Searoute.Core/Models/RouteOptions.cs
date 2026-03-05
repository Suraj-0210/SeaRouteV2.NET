namespace Searoute.Core.Models;

/// <summary>
/// Options for route calculation.
/// </summary>
public sealed class RouteOptions
{
    /// <summary>
    /// Distance unit for the route length. Default is Kilometers.
    /// </summary>
    public DistanceUnit Units { get; init; } = DistanceUnit.Kilometers;

    /// <summary>
    /// Speed of the vessel in knots. Default is 24 knots.
    /// </summary>
    public double SpeedKnots { get; init; } = 24.0;

    /// <summary>
    /// Whether to append origin and destination points to the route. Default is false.
    /// </summary>
    public bool AppendOriginDestination { get; init; } = false;

    /// <summary>
    /// List of passages to restrict (avoid) during route calculation.
    /// Default is Northwest passage only.
    /// </summary>
    public IReadOnlyList<string> Restrictions { get; init; } = new[] { Passage.Northwest };

    /// <summary>
    /// Whether to include closest ports in the route. Default is false.
    /// </summary>
    public bool IncludePorts { get; init; } = false;

    /// <summary>
    /// Port-specific parameters when IncludePorts is true.
    /// </summary>
    public PortParameters? PortParameters { get; init; }

    /// <summary>
    /// Whether to return traversed passages in the result. Default is false.
    /// </summary>
    public bool ReturnPassages { get; init; } = false;

    /// <summary>
    /// Creates default route options.
    /// </summary>
    public static RouteOptions Default => new();
}

/// <summary>
/// Parameters for port selection.
/// </summary>
public sealed class PortParameters
{
    /// <summary>
    /// Filter to include only terminal ports. Default is false.
    /// </summary>
    public bool OnlyTerminals { get; init; } = false;

    /// <summary>
    /// ISO 2-letter country code for port of loading (origin).
    /// </summary>
    public string? CountryOfLoading { get; init; }

    /// <summary>
    /// ISO 2-letter country code for port of discharge (destination).
    /// </summary>
    public string? CountryOfDischarge { get; init; }

    /// <summary>
    /// Whether to apply country restrictions. Can be false, true, or "strict".
    /// </summary>
    public CountryRestrictionMode CountryRestricted { get; init; } = CountryRestrictionMode.None;
}

/// <summary>
/// Mode for country-based port restrictions.
/// </summary>
public enum CountryRestrictionMode
{
    None,
    Standard,
    Strict
}
