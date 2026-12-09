using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Algorithms.Graphs.Walking;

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
        var distances = new int[vertexCount];
        Array.Fill(distances, Unreached);
        var frontier = new Queue<int>();
        distances[source] = 0;
        frontier.Enqueue(source);

        while (frontier.TryDequeue(out var vertex))
        {
            var children = successors.Successors(vertex);

            for (var index = 0; index < children.Count; index++)
            {
                Reach(children.Get(index), distances[vertex] + 1, distances, frontier);
            }
        }

        return distances;
    }

    private static void Reach(int vertex, int distance, int[] distances, Queue<int> frontier)
    {
        if (distances[vertex] == Unreached)
        {
            distances[vertex] = distance;
            frontier.Enqueue(vertex);
        }
    }
}
