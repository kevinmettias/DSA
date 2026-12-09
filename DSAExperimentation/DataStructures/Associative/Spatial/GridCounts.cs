using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.DataStructures.Associative.Spatial;

// The general range counter over a bounded grid (program S; the injected arm of IPointRectangleCounts): each cell's
// point count kept in any two-dimensional point-add rectangle query, its type a type argument and its construction a
// function - a point adds one at its cell, and a rectangle's count is the rectangle's total, clipped to the grid.
// Every IPointAddRectangleQuery the library has - the two-dimensional Fenwick tree, the row-composed trees fixed or
// injected, the scan - becomes a range counter without one of its own, for x in [0, width) and y in [0, height).
/// <summary>Points on a bounded grid, counted per cell in any point-add rectangle query.</summary>
/// <typeparam name="TRectangles">The point-add rectangle query the counts are kept in.</typeparam>
public sealed class GridCounts<TRectangles> : IPointRectangleCounts
    where TRectangles : IPointAddRectangleQuery<int>
{
    private readonly TRectangles _counts;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Builds the counts over a grid, every count zero.</summary>
    /// <param name="width">The number of x-coordinates, 0 to width - 1.</param>
    /// <param name="height">The number of y-coordinates, 0 to height - 1.</param>
    /// <param name="buildCounts">Builds a point-add rectangle query over a matrix, given rows of zeros.</param>
    public GridCounts(int width, int height, Func<int[][], TRectangles> buildCounts)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        ArgumentNullException.ThrowIfNull(buildCounts);
        _counts = buildCounts([.. Enumerable.Range(0, height).Select(_ => new int[width])]);
    }

    /// <inheritdoc/>
    /// <exception cref="ArgumentOutOfRangeException">The point is outside the grid.</exception>
    public void Add(int x, int y)
    {
        _counts.Add(y, x, 1);
        Count++;
    }

    /// <inheritdoc/>
    public int CountIn(int minX, int minY, int maxX, int maxY)
    {
        var clipped = new AxisBox(Math.Max(minX, 0), Math.Max(minY, 0), Math.Min(maxX, _counts.ColumnCount - 1), Math.Min(maxY, _counts.RowCount - 1));

        if (clipped.IsEmpty)
        {
            return 0;
        }

        return _counts.Query(clipped.MinY, clipped.MinX, clipped.MaxY, clipped.MaxX);
    }
}
