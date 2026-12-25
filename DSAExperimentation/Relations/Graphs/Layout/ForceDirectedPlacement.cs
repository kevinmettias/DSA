namespace DSAExperimentation.Relations.Graphs.Layout;

/// <summary>Force-directed two-dimensional placement of vertices with spring edges and pair repulsion.</summary>
public static class ForceDirectedPlacement
{
    private const double MinimumDistance = 1e-6;

    /// <summary>Computes one force-directed layout step set on positions.</summary>
    /// <param name="positions">Current vertex positions [vertex][x, y].</param>
    /// <param name="edges">Weighted attractive springs (from, to, weight).</param>
    /// <param name="iterations">The number of relaxation iterations.</param>
    /// <param name="step">The displacement step size.</param>
    /// <returns>The relaxed positions.</returns>
    public static double[][] Layout(
        double[][] positions,
        IReadOnlyList<(int From, int To, double Weight)> edges,
        int iterations,
        double step = 0.05)
    {
        ArgumentNullException.ThrowIfNull(positions);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegative(iterations);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
        var current = positions.Select(position => (double[])position.Clone()).ToArray();

        for (var iteration = 0; iteration < iterations; iteration++)
        {
            var forces = new double[current.Length][];
            for (var vertex = 0; vertex < current.Length; vertex++)
            {
                forces[vertex] = new double[2];
            }

            foreach (var (from, to, weight) in edges)
            {
                if (from == to)
                {
                    continue;
                }

                var (dx, dy, distance) = Difference(current, from, to);
                var magnitude = weight * (distance - 1.0);
                var fx = magnitude * dx / Math.Max(distance, MinimumDistance);
                var fy = magnitude * dy / Math.Max(distance, MinimumDistance);
                forces[from][0] += fx;
                forces[from][1] += fy;
                forces[to][0] -= fx;
                forces[to][1] -= fy;
            }

            for (var first = 0; first < current.Length; first++)
            {
                for (var second = first + 1; second < current.Length; second++)
                {
                    var (dx, dy, distance) = Difference(current, first, second);
                    var repulsion = 0.05 / Math.Max(distance * distance, MinimumDistance);
                    forces[first][0] -= repulsion * dx / Math.Max(distance, MinimumDistance);
                    forces[first][1] -= repulsion * dy / Math.Max(distance, MinimumDistance);
                    forces[second][0] += repulsion * dx / Math.Max(distance, MinimumDistance);
                    forces[second][1] += repulsion * dy / Math.Max(distance, MinimumDistance);
                }
            }

            for (var vertex = 0; vertex < current.Length; vertex++)
            {
                current[vertex][0] += step * forces[vertex][0];
                current[vertex][1] += step * forces[vertex][1];
            }
        }

        return current;
    }

    private static (double Dx, double Dy, double Distance) Difference(double[][] positions, int from, int to)
    {
        var dx = positions[to][0] - positions[from][0];
        var dy = positions[to][1] - positions[from][1];
        return (dx, dy, Math.Sqrt((dx * dx) + (dy * dy)));
    }
}
