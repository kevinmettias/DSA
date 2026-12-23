namespace DSAExperimentation.Algorithms.EDA;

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

/// <summary>Sequence-pair floorplan dimensions from the horizontal and vertical constraint graphs.</summary>
public static class SequencePair
{
    /// <summary>Computes the compact width and height induced by a sequence pair.</summary>
    /// <param name="widths">The block widths.</param>
    /// <param name="heights">The block heights.</param>
    /// <param name="alpha">The first permutation of block indices.</param>
    /// <param name="beta">The second permutation of block indices.</param>
    /// <returns>The floorplan width and height.</returns>
    public static (double Width, double Height) Dimensions(
        IReadOnlyList<double> widths,
        IReadOnlyList<double> heights,
        IReadOnlyList<int> alpha,
        IReadOnlyList<int> beta)
    {
        ArgumentNullException.ThrowIfNull(widths);
        ArgumentNullException.ThrowIfNull(heights);
        ArgumentNullException.ThrowIfNull(alpha);
        ArgumentNullException.ThrowIfNull(beta);
        var count = widths.Count;
        if (heights.Count != count || alpha.Count != count || beta.Count != count)
        {
            throw new ArgumentException("Every sequence and block list must have the same length.");
        }

        var alphaPosition = new int[count];
        var betaPosition = new int[count];
        for (var index = 0; index < count; index++)
        {
            alphaPosition[alpha[index]] = index;
            betaPosition[beta[index]] = index;
        }

        var horizontal = new double[count];
        var vertical = new double[count];

        for (var index = 0; index < count; index++)
        {
            horizontal[index] = widths[index];
            vertical[index] = heights[index];
        }

        for (var pass = 0; pass < count; pass++)
        {
            for (var first = 0; first < count; first++)
            {
                for (var second = 0; second < count; second++)
                {
                    if (first == second)
                    {
                        continue;
                    }

                    if (alphaPosition[first] < alphaPosition[second]
                        && betaPosition[first] < betaPosition[second])
                    {
                        horizontal[second] = Math.Max(horizontal[second], horizontal[first] + widths[second]);
                    }
                    else if (alphaPosition[first] < alphaPosition[second]
                        && betaPosition[second] < betaPosition[first])
                    {
                        vertical[second] = Math.Max(vertical[second], vertical[first] + heights[second]);
                    }
                }
            }
        }

        return (horizontal.Max(), vertical.Max());
    }
}
