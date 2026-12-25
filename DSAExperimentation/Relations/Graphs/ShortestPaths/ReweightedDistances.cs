using System.Numerics;
using DSAExperimentation.Relations.Graphs.Adjacency;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

// Johnson's way to every distance when some weights are negative and the graph is sparse. A vertex joined to every other at
// weight 0 has a distance p(v) to each, and w + p(u) - p(v) is never negative on an edge from u to v. Along a path these
// differences cancel but for the two ends, so the shortest paths are the same ones, and Dijkstra finds them from each
// source. AllPairsShortestPaths costs the cube of the number of vertices whatever the edges are.
/// <summary>Distances between every two vertices, by one Bellman-Ford and one Dijkstra for each source.</summary>
public static class ReweightedDistances
{
    /// <summary>Finds every distance.</summary>
    /// <typeparam name="TWeight">The integer type of the weights.</typeparam>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Directed edges, whose weights may be negative.</param>
    /// <param name="distances">The distance from each vertex to each, or null where there is no path.</param>
    /// <returns>False when a cycle has a negative sum, and then there are no distances.</returns>
    public static bool TryCompute<TWeight>(
        int vertexCount, IReadOnlyList<(int From, int To, TWeight Weight)> edges, out TWeight?[,] distances)
        where TWeight : struct, IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
    {
        distances = new TWeight?[vertexCount, vertexCount];

        if (!TryFindPotentials(vertexCount, edges, out var potentials))
        {
            return false;
        }

        var reweighted = new CompressedWeightedSuccessors<TWeight>(new(
            vertexCount, [.. edges.Select(edge => (edge.From, edge.To, edge.Weight + potentials[edge.From] - potentials[edge.To]))]));
        var vertices = new DenseRangeVertices(vertexCount);

        for (var source = 0; source < vertexCount; source++)
        {
            var found = ShortestPath.Dijkstra<
                CompressedWeightedSuccessors<TWeight>, DenseRangeVertices, int, CompressedWeightedEdges<TWeight>, TWeight>(reweighted, vertices, source);

            for (var target = 0; target < vertexCount; target++)
            {
                distances[source, target] = found.TryGetValue(target, out var distance)
                    ? distance - potentials[source] + potentials[target]
                    : null;
            }
        }

        return true;
    }

    private static bool TryFindPotentials<TWeight>(
        int vertexCount, IReadOnlyList<(int From, int To, TWeight Weight)> edges, out Dictionary<int, TWeight> potentials)
        where TWeight : struct, IBinaryInteger<TWeight>, IMinMaxValue<TWeight>
    {
        var withOrigin = new CompressedWeightedSuccessors<TWeight>(new(
            vertexCount + 1, [.. edges, .. Enumerable.Range(0, vertexCount).Select(vertex => (vertexCount, vertex, TWeight.Zero))]));

        return BellmanFord.TryComputeDistances<
            CompressedWeightedSuccessors<TWeight>, DenseRangeVertices, int, CompressedWeightedEdges<TWeight>, TWeight>(
            withOrigin, new(vertexCount + 1), source: vertexCount, out potentials);
    }
}
