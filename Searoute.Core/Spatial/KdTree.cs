namespace Searoute.Core.Spatial;

using Searoute.Core.Models;

/// <summary>
/// A 2D KD-Tree for efficient nearest neighbor queries on geographic coordinates.
/// </summary>
public sealed class KdTree
{
    private readonly KdNode? _root;
    private const int Dimensions = 2;

    public KdTree(IEnumerable<Coordinate> points)
    {
        var pointList = points.ToList();
        _root = pointList.Count > 0 ? BuildTree(pointList, 0) : null;
    }

    /// <summary>
    /// Finds the nearest coordinate to the query point.
    /// </summary>
    public Coordinate Query(Coordinate point)
    {
        if (_root == null)
            throw new InvalidOperationException("KD-Tree is empty.");

        return QueryRecursive(point, _root, 0, _root.Point);
    }

    private static KdNode BuildTree(List<Coordinate> points, int depth)
    {
        if (points.Count == 0)
            return null!;

        var axis = depth % Dimensions;
        
        // Sort by longitude (axis 0) or latitude (axis 1)
        points.Sort((a, b) =>
        {
            var aVal = axis == 0 ? a.Longitude : a.Latitude;
            var bVal = axis == 0 ? b.Longitude : b.Latitude;
            return aVal.CompareTo(bVal);
        });

        var median = points.Count / 2;
        
        return new KdNode
        {
            Point = points[median],
            Left = BuildTree(points.Take(median).ToList(), depth + 1),
            Right = BuildTree(points.Skip(median + 1).ToList(), depth + 1)
        };
    }

    private static Coordinate QueryRecursive(
        Coordinate target,
        KdNode? node,
        int depth,
        Coordinate currentBest)
    {
        if (node == null)
            return currentBest;

        var axis = depth % Dimensions;
        var targetVal = axis == 0 ? target.Longitude : target.Latitude;
        var nodeVal = axis == 0 ? node.Point.Longitude : node.Point.Latitude;

        // Determine which subtree to search first
        var (nextNode, oppositeNode) = targetVal < nodeVal
            ? (node.Left, node.Right)
            : (node.Right, node.Left);

        // Search the near subtree
        var nextBest = QueryRecursive(target, nextNode, depth + 1, currentBest);

        // Update best if current node is closer
        if (Distance(target, node.Point) < Distance(target, nextBest))
            nextBest = node.Point;

        // Check if we need to search the opposite subtree
        if (Math.Abs(targetVal - nodeVal) < Distance(target, nextBest))
        {
            var oppositeBest = QueryRecursive(target, oppositeNode, depth + 1, nextBest);
            if (Distance(target, oppositeBest) < Distance(target, nextBest))
                nextBest = oppositeBest;
        }

        return nextBest;
    }

    private static double Distance(Coordinate p1, Coordinate p2)
    {
        var dx = p1.Longitude - p2.Longitude;
        var dy = p1.Latitude - p2.Latitude;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private sealed class KdNode
    {
        public required Coordinate Point { get; init; }
        public KdNode? Left { get; init; }
        public KdNode? Right { get; init; }
    }
}
