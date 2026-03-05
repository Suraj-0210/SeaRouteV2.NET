namespace Searoute.Core.Graph;

using QuikGraph;
using QuikGraph.Algorithms;
using Searoute.Core.Models;
using Searoute.Core.Spatial;
using Searoute.Core.Utilities;

/// <summary>
/// Represents a maritime network graph for route calculation.
/// </summary>
public sealed class MaritimeNetwork
{
    private readonly UndirectedGraph<Coordinate, Edge<Coordinate>> _graph;
    private readonly Dictionary<(Coordinate, Coordinate), EdgeData> _edgeData;
    private readonly KdTree _kdTree;
    private IReadOnlyList<string> _restrictions;

    public MaritimeNetwork()
    {
        _graph = new UndirectedGraph<Coordinate, Edge<Coordinate>>();
        _edgeData = new Dictionary<(Coordinate, Coordinate), EdgeData>();
        _restrictions = new[] { Passage.Northwest };
        _kdTree = new KdTree(Array.Empty<Coordinate>());
    }

    private MaritimeNetwork(
        UndirectedGraph<Coordinate, Edge<Coordinate>> graph,
        Dictionary<(Coordinate, Coordinate), EdgeData> edgeData,
        KdTree kdTree,
        IReadOnlyList<string> restrictions)
    {
        _graph = graph;
        _edgeData = edgeData;
        _kdTree = kdTree;
        _restrictions = restrictions;
    }

    /// <summary>
    /// Gets or sets the list of restricted passages.
    /// </summary>
    public IReadOnlyList<string> Restrictions
    {
        get => _restrictions;
        set => _restrictions = value ?? Array.Empty<string>();
    }

    /// <summary>
    /// Adds a node to the network.
    /// </summary>
    public void AddNode(Coordinate coordinate)
    {
        _graph.AddVertex(coordinate);
    }

    /// <summary>
    /// Adds an edge to the network.
    /// </summary>
    public void AddEdge(Coordinate from, Coordinate to, double? weight = null, string? passage = null)
    {
        if (!_graph.ContainsVertex(from))
            _graph.AddVertex(from);
        
        if (!_graph.ContainsVertex(to))
            _graph.AddVertex(to);

        var edge = new Edge<Coordinate>(from, to);
        _graph.AddEdge(edge);

        var calculatedWeight = weight ?? DistanceCalculator.CalculateInMeters(from, to) / 1000.0;
        
        _edgeData[(from, to)] = new EdgeData(calculatedWeight, passage);
        _edgeData[(to, from)] = new EdgeData(calculatedWeight, passage); // Bidirectional
    }

    /// <summary>
    /// Rebuilds the KD-Tree index with current vertices.
    /// </summary>
    public void RebuildIndex()
    {
        var kdTree = new KdTree(_graph.Vertices);
        var newNetwork = new MaritimeNetwork(_graph, _edgeData, kdTree, _restrictions);
        
        // Copy back
        typeof(MaritimeNetwork)
            .GetField("_kdTree", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(this, kdTree);
    }

    /// <summary>
    /// Finds the nearest node to the given coordinate.
    /// </summary>
    public Coordinate FindNearestNode(Coordinate coordinate)
    {
        return _kdTree.Query(coordinate);
    }

    /// <summary>
    /// Gets edge data for a specific edge.
    /// </summary>
    public EdgeData? GetEdgeData(Coordinate from, Coordinate to)
    {
        return _edgeData.TryGetValue((from, to), out var data) ? data : null;
    }

    /// <summary>
    /// Calculates the shortest path between two coordinates using Dijkstra's algorithm.
    /// </summary>
    public IReadOnlyList<Coordinate>? CalculateShortestPath(Coordinate origin, Coordinate destination)
    {
        var originNode = FindNearestNode(origin);
        var destinationNode = FindNearestNode(destination);

        // Custom weight function that returns infinity for restricted passages
        double EdgeWeight(Edge<Coordinate> edge)
        {
            var data = GetEdgeData(edge.Source, edge.Target);
            if (data == null)
                return double.PositiveInfinity;

            if (data.Passage != null && _restrictions.Contains(data.Passage))
                return double.PositiveInfinity;

            return data.Weight;
        }

        try
        {
            var tryGetPath = _graph.ShortestPathsDijkstra(EdgeWeight, originNode);
            
            if (tryGetPath(destinationNode, out var path))
            {
                var coordinates = new List<Coordinate> { originNode };
                coordinates.AddRange(path.Select(e => e.Target));
                return coordinates;
            }
        }
        catch
        {
            // Path not found
        }

        return null;
    }

    /// <summary>
    /// Gets the total number of nodes in the network.
    /// </summary>
    public int NodeCount => _graph.VertexCount;

    /// <summary>
    /// Gets the total number of edges in the network.
    /// </summary>
    public int EdgeCount => _graph.EdgeCount;
}

/// <summary>
/// Data associated with an edge in the maritime network.
/// </summary>
public sealed record EdgeData(double Weight, string? Passage);
