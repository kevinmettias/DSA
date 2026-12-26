using DSAExperimentation.Products.Sequences.Synchronous;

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

        return SynchronousSteps.After<double[], TowardTheNeighbors>(
            new(neighbors, lambda), [.. coordinates.Select(point => (double[])point.Clone())], iterations);
    }

    private readonly struct TowardTheNeighbors(IReadOnlyList<int[]> neighbors, double lambda) : ISynchronousStep<double[]>
    {
        public void Step(ReadOnlySpan<double[]> current, Span<double[]> next)
        {
            for (var vertex = 0; vertex < current.Length; vertex++)
            {
                next[vertex] = [.. current[vertex]];

                for (var dimension = 0; neighbors[vertex].Length > 0 && dimension < next[vertex].Length; dimension++)
                {
                    var total = 0.0;

                    foreach (var neighbor in neighbors[vertex])
                    {
                        total += current[neighbor][dimension];
                    }

                    next[vertex][dimension] += lambda * ((total / neighbors[vertex].Length) - current[vertex][dimension]);
                }
            }
        }
    }
}
