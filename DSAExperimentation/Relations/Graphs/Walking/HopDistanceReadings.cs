using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;

namespace DSAExperimentation.Relations.Graphs.Walking;

// The consumer the unweighted representations are measured under (program S): every vertex's distance in edges from a
// source, by breadth-first search over a graph with dense vertex ids - written once against ISuccessors and run
// unchanged over the node graph, the arrays per vertex, the compressed runs, the sorted edge list and the bit matrix.
/// <summary>Readings of a dense-id graph that rely on its successors alone.</summary>
public static class HopDistanceReadings
{
    // The distance a vertex the source does not reach keeps.
    private const int Unreached = -1;

    /// <summary>Each vertex's distance in edges from the source, or -1 when the source does not reach it.</summary>
    /// <typeparam name="TSuccessors">The graph's successors.</typeparam>
    /// <typeparam name="TChildren">The view over one vertex's successors.</typeparam>
    /// <param name="successors">The graph.</param>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="source">The vertex the distances are measured from.</param>
    /// <returns>One distance per vertex.</returns>
    public static int[] DistancesFrom<TSuccessors, TChildren>(TSuccessors successors, int vertexCount, int source)
        where TSuccessors : ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int>
    {
        var steps = new DenseVertexMap<int, int, DenseRangeVertices>(new(vertexCount));
        FewestSteps.From<
            int, TChildren, TSuccessors, DenseVertexMap<int, int, DenseRangeVertices>, EveryVertex<int, int>, DiscardingVertexSink<int, int>>(
            successors, [source], steps, default, default);

        var distances = new int[vertexCount];

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            distances[vertex] = steps.TryGetValue(vertex, out var distance) ? distance : Unreached;
        }

        return distances;
    }
}
