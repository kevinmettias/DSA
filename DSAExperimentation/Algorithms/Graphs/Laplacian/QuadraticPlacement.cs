using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Algorithms.Graphs.Laplacian;

// Springs between the vertices, some of which are nailed down, come to rest where the sum of weight times squared length
// is least. There every free vertex is at the weighted mean of its neighbors, which is one linear equation for each and
// the same system in every coordinate: the Laplacian without the rows of the fixed vertices. Tutte's theorem is about
// this placement: a planar graph that stays connected without any two of its vertices, with a face nailed to a convex
// polygon, comes to rest without a crossing.
/// <summary>The placement of a graph's free vertices with the least sum of weighted squared lengths.</summary>
public static class QuadraticPlacement
{
    /// <summary>Places the free vertices between the fixed ones.</summary>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edges">The edges with positive weights.</param>
    /// <param name="fixedPositions">The positions of the fixed vertices, all with as many coordinates.</param>
    /// <returns>The position of every vertex.</returns>
    /// <exception cref="ArgumentException">A free vertex is not connected to any fixed one.</exception>
    public static double[][] Place(
        int vertexCount, IReadOnlyList<(int From, int To, double Weight)> edges,
        IReadOnlyDictionary<int, double[]> fixedPositions)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentNullException.ThrowIfNull(fixedPositions);
        if (fixedPositions.Count == 0 || edges.Any(edge => !(edge.Weight > 0.0)))
        {
            throw new ArgumentException("Some vertex must be fixed, and every weight must be positive.", nameof(fixedPositions));
        }

        int[] free = [.. Enumerable.Range(0, vertexCount).Where(vertex => !fixedPositions.ContainsKey(vertex))];
        var rows = free.Select((vertex, row) => (vertex, row)).ToDictionary(pair => pair.vertex, pair => pair.row);
        var dimension = fixedPositions.Values.First().Length;
        var laplacian = new double[free.Length, free.Length];
        var pulls = Enumerable.Range(0, dimension).Select(_ => new double[free.Length]).ToArray();
        foreach (var (from, to, weight) in edges.Where(edge => edge.From != edge.To))
        {
            Pull(from, to, weight);
            Pull(to, from, weight);
        }

        var coordinates = pulls.Select(pull => LinearSystem.Solve(laplacian, pull)
            ?? throw new ArgumentException("Every free vertex must be connected to a fixed one.", nameof(edges))).ToArray();
        return [.. Enumerable.Range(0, vertexCount).Select(vertex => fixedPositions.TryGetValue(vertex, out var position)
            ? [.. position]
            : coordinates.Select(coordinate => coordinate[rows[vertex]]).ToArray())];

        void Pull(int vertex, int other, double weight)
        {
            if (!rows.TryGetValue(vertex, out var row))
            {
                return;
            }

            laplacian[row, row] += weight;
            if (rows.TryGetValue(other, out var column))
            {
                laplacian[row, column] -= weight;
                return;
            }

            for (var axis = 0; axis < dimension; axis++)
            {
                pulls[axis][row] += weight * fixedPositions[other][axis];
            }
        }
    }
}
