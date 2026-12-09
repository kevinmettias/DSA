using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.DataStructures.Associative.Spatial;

// The problem-minimal range counter (program S, rung 7; IPointRectangleCounts): the points kept in arrival order and
// every one checked against the rectangle - O(1) to add, O(n) to count, nothing kept beyond the points. What wins
// when the points are few.
/// <summary>Points kept in arrival order, a rectangle's count found by checking each.</summary>
public sealed class PointList : IPointRectangleCounts
{
    private readonly List<(int X, int Y)> _points = [];

    /// <inheritdoc/>
    public int Count => _points.Count;

    /// <inheritdoc/>
    public void Add(int x, int y) => _points.Add((x, y));

    /// <inheritdoc/>
    public int CountIn(int minX, int minY, int maxX, int maxY)
    {
        var box = new AxisBox(minX, minY, maxX, maxY);

        return _points.Count(point => box.Contains(point.X, point.Y));
    }
}
