namespace Searoute.Core.Graph;

using Searoute.Core.Models;
using Searoute.Core.Spatial;

/// <summary>
/// Represents a network of maritime ports.
/// </summary>
public sealed class PortsNetwork
{
    private readonly Dictionary<Coordinate, PortNode> _ports;
    private KdTree? _kdTree;

    public PortsNetwork()
    {
        _ports = new Dictionary<Coordinate, PortNode>();
    }

    /// <summary>
    /// Adds a port to the network.
    /// </summary>
    public void AddPort(Coordinate coordinate, PortNode portData)
    {
        _ports[coordinate] = portData;
        _kdTree = null; // Invalidate index
    }

    /// <summary>
    /// Rebuilds the spatial index.
    /// </summary>
    public void RebuildIndex()
    {
        _kdTree = new KdTree(_ports.Keys);
    }

    /// <summary>
    /// Queries ports with optional filters.
    /// </summary>
    public PortsNetwork Query(
        bool? onlyTerminals = null,
        string? country = null,
        string? toCountry = null,
        bool strict = false)
    {
        var filtered = _ports.AsEnumerable();

        if (onlyTerminals == true)
        {
            filtered = filtered.Where(p => p.Value.IsTerminal == true);
        }

        if (!string.IsNullOrEmpty(country))
        {
            filtered = filtered.Where(p => 
                p.Value.PortCode?.StartsWith(country, StringComparison.OrdinalIgnoreCase) == true);
        }

        if (!string.IsNullOrEmpty(toCountry))
        {
            filtered = filtered.Where(p => 
                p.Value.ToCountries?.Contains(toCountry, StringComparer.OrdinalIgnoreCase) == true);
        }

        var result = new PortsNetwork();
        foreach (var (coord, port) in filtered)
        {
            result.AddPort(coord, port);
        }

        if (strict && result._ports.Count == 0)
        {
            throw new InvalidOperationException(
                $"No ports found for query: terminals={onlyTerminals}, country={country}, toCountry={toCountry}");
        }

        result.RebuildIndex();
        return result.PortCount > 0 ? result : this;
    }

    /// <summary>
    /// Finds the nearest port to the given coordinate.
    /// </summary>
    public Coordinate? FindNearestPort(Coordinate coordinate)
    {
        if (_kdTree == null)
            RebuildIndex();

        if (_ports.Count == 0)
            return null;

        return _kdTree!.Query(coordinate);
    }

    /// <summary>
    /// Gets port data for a specific coordinate.
    /// </summary>
    public PortNode? GetPortData(Coordinate coordinate)
    {
        return _ports.TryGetValue(coordinate, out var port) ? port : null;
    }

    /// <summary>
    /// Gets the total number of ports.
    /// </summary>
    public int PortCount => _ports.Count;

    /// <summary>
    /// Gets all ports in the network.
    /// </summary>
    public IReadOnlyDictionary<Coordinate, PortNode> GetAllPorts() => _ports;
}

/// <summary>
/// Represents a port node with metadata.
/// </summary>
public sealed record PortNode
{
    public required string PortCode { get; init; }
    public required string Name { get; init; }
    public required string Country { get; init; }
    public bool? IsTerminal { get; init; }
    public IReadOnlyList<string>? ToCountries { get; init; }
}
