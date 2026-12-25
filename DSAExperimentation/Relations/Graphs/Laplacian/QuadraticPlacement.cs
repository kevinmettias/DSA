using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Relations.Graphs.Laplacian;

// Springs between the vertices, some of which are nailed down, come to rest where the sum of weight times squared length
// is least. There every free vertex is at the weighted mean of its neighbors, so each coordinate is the potential of a
// network that conducts what the springs weigh and is held at the fixed vertices. Tutte's theorem is about this placement: a planar graph that stays connected without any two of its vertices, with a face nailed to a convex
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

        var network = new PotentialNetwork<double, RealElimination>(vertexCount, edges);
        var dimension = fixedPositions.Values.First().Length;
        var coordinates = Enumerable.Range(0, dimension).Select(axis => network.Potentials(
                fixedPositions.ToDictionary(pair => pair.Key, pair => pair.Value[axis]))
            ?? throw new ArgumentException("Every free vertex must be connected to a fixed one.", nameof(edges))).ToArray();

        return [.. Enumerable.Range(0, vertexCount).Select(vertex => coordinates.Select(coordinate => coordinate[vertex]).ToArray())];
    }
}
