namespace Searoute.Core;

using Microsoft.Extensions.Caching.Memory;
using Searoute.Core.Graph;
using Searoute.Core.Models;
using Searoute.Core.Utilities;
using Searoute.Data.Loaders;

/// <summary>
/// Main service for calculating maritime routes.
/// </summary>
public sealed class SearouteService
{
    private static readonly Lazy<SearouteService> LazyInstance = new(() => new SearouteService());
    private readonly Lazy<MaritimeNetwork> _maritimeNetwork;
    private readonly Lazy<PortsNetwork> _portsNetwork;

    /// <summary>
    /// Gets the singleton instance of the Searoute service.
    /// </summary>
    public static SearouteService Instance => LazyInstance.Value;

    private SearouteService()
    {
        _maritimeNetwork = new Lazy<MaritimeNetwork>(LoadMaritimeNetwork);
        _portsNetwork = new Lazy<PortsNetwork>(LoadPortsNetwork);
    }

    /// <summary>
    /// Calculates the shortest sea route between two coordinates.
    /// </summary>
    public Task<RouteResult> CalculateRouteAsync(
        Coordinate origin,
        Coordinate destination,
        RouteOptions? options = null)
    {
        return Task.Run(() => CalculateRoute(origin, destination, options));
    }

    /// <summary>
    /// Calculates the shortest sea route between two coordinates (synchronous).
    /// </summary>
    public RouteResult CalculateRoute(
        Coordinate origin,
        Coordinate destination,
        RouteOptions? options = null)
    {
        options ??= RouteOptions.Default;

        var marnet = CloneMaritimeNetwork();
        marnet.Restrictions = options.Restrictions;

        var ports = _portsNetwork.Value;
        
        var actualOrigin = origin;
        var actualDestination = destination;
        PortInfo? portOrigin = null;
        PortInfo? portDestination = null;

        // Handle port selection
        if (options.IncludePorts && options.PortParameters != null)
        {
            var portParams = options.PortParameters;
            
            // Query ports for origin
            var originPorts = ports.Query(
                portParams.OnlyTerminals,
                portParams.CountryOfLoading,
                portParams.CountryOfDischarge,
                portParams.CountryRestricted == CountryRestrictionMode.Strict);

            var nearestOriginPort = originPorts.FindNearestPort(origin);
            if (nearestOriginPort != null)
            {
                actualOrigin = nearestOriginPort.Value;
                var portData = originPorts.GetPortData(nearestOriginPort.Value);
                if (portData != null)
                {
                    portOrigin = new PortInfo
                    {
                        Port = portData.PortCode,
                        Name = portData.Name,
                        Country = portData.Country,
                        Coordinate = nearestOriginPort.Value,
                        IsTerminal = portData.IsTerminal
                    };
                }
            }

            // Query ports for destination
            var destPorts = ports.Query(
                portParams.OnlyTerminals,
                portParams.CountryOfDischarge);

            var nearestDestPort = destPorts.FindNearestPort(destination);
            if (nearestDestPort != null)
            {
                actualDestination = nearestDestPort.Value;
                var portData = destPorts.GetPortData(nearestDestPort.Value);
                if (portData != null)
                {
                    portDestination = new PortInfo
                    {
                        Port = portData.PortCode,
                        Name = portData.Name,
                        Country = portData.Country,
                        Coordinate = nearestDestPort.Value,
                        IsTerminal = portData.IsTerminal
                    };
                }
            }
        }

        // Calculate shortest path
        var path = marnet.CalculateShortestPath(actualOrigin, actualDestination);
        if (path == null || path.Count == 0)
        {
            path = new List<Coordinate>();
        }

        // Build final coordinate list
        var finalPath = new List<Coordinate>(path);

        if (options.AppendOriginDestination)
        {
            if (actualOrigin != origin)
                finalPath.Insert(0, origin);
            if (actualDestination != destination)
                finalPath.Add(destination);
        }

        // Normalize coordinates for date line crossing
        var normalizedPath = CoordinateNormalizer.NormalizeSequence(finalPath);

        // Calculate distance and duration
        var distance = DistanceCalculator.CalculatePathLength(normalizedPath, options.Units);
        var duration = DistanceCalculator.CalculateDuration(options.SpeedKnots, distance, options.Units);

        // Get traversed passages
        List<string>? traversedPassages = null;
        if (options.ReturnPassages && path.Count > 1)
        {
            traversedPassages = new List<string>();
            for (var i = 0; i < path.Count - 1; i++)
            {
                var edgeData = marnet.GetEdgeData(path[i], path[i + 1]);
                if (edgeData?.Passage != null)
                {
                    traversedPassages.Add(edgeData.Passage);
                }
            }
            traversedPassages = Passage.FilterValidPassages(traversedPassages).ToList();
        }

        return new RouteResult
        {
            Coordinates = normalizedPath,
            Properties = new RouteProperties
            {
                Length = distance,
                Units = options.Units.ToShortString(),
                DurationHours = duration,
                PortOrigin = portOrigin,
                PortDestination = portDestination,
                TraversedPassages = traversedPassages
            }
        };
    }

    private MaritimeNetwork CloneMaritimeNetwork()
    {
        // For now, return the cached instance
        // In production, implement proper cloning if needed
        return _maritimeNetwork.Value;
    }

    private static MaritimeNetwork LoadMaritimeNetwork()
    {
        var (nodes, edges) = GeoJsonLoader.LoadMaritimeNetwork();
        var network = new MaritimeNetwork();

        // Add all nodes
        foreach (var node in nodes)
        {
            network.AddNode(new Coordinate(node.Longitude, node.Latitude));
        }

        // Add all edges
        foreach (var edge in edges)
        {
            var from = new Coordinate(edge.FromLongitude, edge.FromLatitude);
            var to = new Coordinate(edge.ToLongitude, edge.ToLatitude);
            network.AddEdge(from, to, passage: edge.Passage);
        }

        network.RebuildIndex();
        return network;
    }

    private static PortsNetwork LoadPortsNetwork()
    {
        var ports = GeoJsonLoader.LoadPorts();
        var network = new PortsNetwork();

        foreach (var port in ports)
        {
            var coord = new Coordinate(port.Longitude, port.Latitude);
            var portNode = new PortNode
            {
                PortCode = port.PortCode,
                Name = port.Name,
                Country = port.Country,
                IsTerminal = port.IsTerminal,
                ToCountries = port.ToCountries
            };
            network.AddPort(coord, portNode);
        }

        network.RebuildIndex();
        return network;
    }
}
