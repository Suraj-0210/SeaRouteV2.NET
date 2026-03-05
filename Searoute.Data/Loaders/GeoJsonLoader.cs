namespace Searoute.Data.Loaders;

using NetTopologySuite.Features;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Reflection;
using System.Text.Json;

/// <summary>
/// Loads GeoJSON data from embedded resources.
/// </summary>
public static class GeoJsonLoader
{
    private static readonly GeoJsonReader GeoJsonReader = new();

    /// <summary>
    /// Loads a GeoJSON feature collection from an embedded resource.
    /// </summary>
    public static FeatureCollection LoadFromResource(string resourceName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var fullResourceName = $"Searoute.Data.Assets.{resourceName}";

        using var stream = assembly.GetManifestResourceStream(fullResourceName);
        if (stream == null)
            throw new FileNotFoundException($"Embedded resource not found: {fullResourceName}");

        using var reader = new StreamReader(stream);
        var geoJson = reader.ReadToEnd();

        var featureCollection = GeoJsonReader.Read<FeatureCollection>(geoJson);
        return featureCollection ?? throw new InvalidOperationException("Failed to parse GeoJSON");
    }

    /// <summary>
    /// Loads maritime network data from GeoJSON.
    /// </summary>
    public static (List<CoordinateData> Nodes, List<EdgeData> Edges) LoadMaritimeNetwork()
    {
        var nodes = new List<CoordinateData>();
        var edges = new List<EdgeData>();
        var nodeSet = new HashSet<(double, double)>();

        // Load main maritime network
        var marnet = LoadFromResource("marnet.geojson");
        ProcessFeatureCollection(marnet, nodes, edges, nodeSet);

        // Load additional segments
        try
        {
            var segments = LoadFromResource("segment.geojson");
            ProcessFeatureCollection(segments, nodes, edges, nodeSet);
        }
        catch
        {
            // Segments file is optional
        }

        return (nodes, edges);
    }

    /// <summary>
    /// Loads ports network data from GeoJSON.
    /// </summary>
    public static List<PortData> LoadPorts()
    {
        var ports = new List<PortData>();
        var featureCollection = LoadFromResource("ports.geojson");

        foreach (var feature in featureCollection)
        {
            if (feature.Geometry is Point point)
            {
                var coord = point.Coordinate;
                var attrs = feature.Attributes;

                var portData = new PortData
                {
                    Longitude = coord.X,
                    Latitude = coord.Y,
                    PortCode = attrs.GetOptionalValue("port")?.ToString() ?? "",
                    Name = attrs.GetOptionalValue("name")?.ToString() ?? "",
                    Country = attrs.GetOptionalValue("cty")?.ToString() ?? "",
                    IsTerminal = ParseBool(attrs.GetOptionalValue("t")),
                    ToCountries = ParseStringArray(attrs.GetOptionalValue("to_cty"))
                };

                if (!string.IsNullOrEmpty(portData.PortCode) && !string.IsNullOrEmpty(portData.Country))
                {
                    ports.Add(portData);
                }
            }
        }

        return ports;
    }

    private static void ProcessFeatureCollection(
        FeatureCollection featureCollection,
        List<CoordinateData> nodes,
        List<EdgeData> edges,
        HashSet<(double, double)> nodeSet)
    {
        foreach (var feature in featureCollection)
        {
            var attrs = feature.Attributes;
            var passage = attrs.GetOptionalValue("passage")?.ToString();

            if (feature.Geometry is LineString lineString)
            {
                ProcessLineString(lineString.Coordinates, passage, nodes, edges, nodeSet);
            }
            else if (feature.Geometry is MultiLineString multiLineString)
            {
                foreach (var line in multiLineString.Geometries.Cast<LineString>())
                {
                    ProcessLineString(line.Coordinates, passage, nodes, edges, nodeSet);
                }
            }
        }
    }

    private static void ProcessLineString(
        Coordinate[] coordinates,
        string? passage,
        List<CoordinateData> nodes,
        List<EdgeData> edges,
        HashSet<(double, double)> nodeSet)
    {
        for (var i = 0; i < coordinates.Length; i++)
        {
            var coord = coordinates[i];
            var key = (coord.X, coord.Y);

            if (nodeSet.Add(key))
            {
                nodes.Add(new CoordinateData { Longitude = coord.X, Latitude = coord.Y });
            }

            if (i < coordinates.Length - 1)
            {
                var nextCoord = coordinates[i + 1];
                edges.Add(new EdgeData
                {
                    FromLongitude = coord.X,
                    FromLatitude = coord.Y,
                    ToLongitude = nextCoord.X,
                    ToLatitude = nextCoord.Y,
                    Passage = passage
                });
            }
        }
    }

    private static bool? ParseBool(object? value)
    {
        if (value == null) return null;
        if (value is bool b) return b;
        if (value is JsonElement je && je.ValueKind == JsonValueKind.True) return true;
        if (value is JsonElement je2 && je2.ValueKind == JsonValueKind.False) return false;
        if (value is long l) return l != 0;
        if (value is double d) return d != 0;
        return bool.TryParse(value.ToString(), out var result) ? result : null;
    }

    private static List<string>? ParseStringArray(object? value)
    {
        if (value == null) return null;
        
        if (value is JsonElement je && je.ValueKind == JsonValueKind.Array)
        {
            return je.EnumerateArray()
                .Select(e => e.GetString())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList()!;
        }

        return null;
    }
}

public sealed record CoordinateData
{
    public required double Longitude { get; init; }
    public required double Latitude { get; init; }
}

public sealed record EdgeData
{
    public required double FromLongitude { get; init; }
    public required double FromLatitude { get; init; }
    public required double ToLongitude { get; init; }
    public required double ToLatitude { get; init; }
    public string? Passage { get; init; }
}

public sealed record PortData
{
    public required double Longitude { get; init; }
    public required double Latitude { get; init; }
    public required string PortCode { get; init; }
    public required string Name { get; init; }
    public required string Country { get; init; }
    public bool? IsTerminal { get; init; }
    public List<string>? ToCountries { get; init; }
}
