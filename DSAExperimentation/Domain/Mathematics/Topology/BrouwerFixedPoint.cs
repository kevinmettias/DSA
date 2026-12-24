namespace DSAExperimentation.Domain.Mathematics.Topology;

// Both a point and its image have coordinates that add up to 1, so some coordinate that is not 0 does not grow. With that as its
// label, a cell with all labels has a corner near it at which each coordinate does not grow. In a small cell the corners and
// their images are close together, so no coordinate grows much there, and as they add up to 1, none shrinks much either.
/// <summary>A point that a continuous map of a simplex to itself hardly moves.</summary>
public static class BrouwerFixedPoint
{
    /// <summary>Finds a point near its own image.</summary>
    /// <param name="map">A continuous map from the lists of numbers that are not negative and add up to 1 to such lists.</param>
    /// <param name="size">How many numbers a list has.</param>
    /// <param name="grid">Into how many parts each edge is cut. The point moves by less the larger this is.</param>
    /// <returns>
    /// The middle of a cell of the grid with a corner for each coordinate at which the map does not make it larger. Where the grid
    /// gets finer without end, such points gather at a fixed point.
    /// </returns>
    public static double[] Near(Func<IReadOnlyList<double>, IReadOnlyList<double>> map, int size, int grid)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);

        return Middle(
            SpernerLabeling.CompleteCell(size - 1, grid, point =>
            {
                double[] from = [.. point.Select(coordinate => coordinate / (double)grid)];
                var to = map(from);

                // Rounding may let every coordinate grow a little, so the one that grows least is taken.
                return Enumerable.Range(0, size).Where(place => point[place] > 0).MinBy(place => to[place] - from[place]);
            }),
            grid);
    }

    internal static double[] Middle(int[][] corners, int grid) =>
        [.. Enumerable.Range(0, corners.Length).Select(place => corners.Sum(corner => (long)corner[place]) / ((double)corners.Length * grid))];
}
