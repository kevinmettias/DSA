namespace DSAExperimentation.Relations.Graphs.Layout;

/// <summary>Laplacian smoothing of vertex positions over a neighbour graph.</summary>
public static class LaplacianSmoothing
{
    /// <summary>Moves each vertex toward the average of its neighbours by a Laplacian step.</summary>
    /// <param name="coordinates">The vertex positions.</param>
    /// <param name="neighbors">The neighbour indices of each vertex.</param>
    /// <param name="lambda">The step size in (0, 1].</param>
    /// <param name="iterations">The number of smoothing iterations.</param>
    /// <returns>The smoothed vertex positions.</returns>
    public static double[][] Smooth(
        double[][] coordinates, IReadOnlyList<int[]> neighbors, double lambda, int iterations)
    {
        ArgumentNullException.ThrowIfNull(coordinates);
        ArgumentNullException.ThrowIfNull(neighbors);
        if (coordinates.Length != neighbors.Count)
        {
            throw new ArgumentException("There must be one neighbour list per vertex.", nameof(neighbors));
        }

        if (lambda <= 0.0 || lambda > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(lambda), lambda, "Lambda must be in (0, 1].");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(iterations);
        var current = coordinates.Select(point => (double[])point.Clone()).ToArray();

        for (var iteration = 0; iteration < iterations; iteration++)
        {
            var next = new double[current.Length][];

            for (var vertex = 0; vertex < current.Length; vertex++)
            {
                var adjacent = neighbors[vertex];
                next[vertex] = (double[])current[vertex].Clone();

                if (adjacent.Length == 0)
                {
                    continue;
                }

                for (var dimension = 0; dimension < current[vertex].Length; dimension++)
                {
                    var average = 0.0;
                    foreach (var neighbor in adjacent)
                    {
                        average += current[neighbor][dimension];
                    }

                    average /= adjacent.Length;
                    next[vertex][dimension] += lambda * (average - current[vertex][dimension]);
                }
            }

            current = next;
        }

        return current;
    }
}
