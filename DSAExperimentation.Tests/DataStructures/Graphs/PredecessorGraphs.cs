using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The graphs the predecessor contract runs over: seeded undirected multigraphs as the compressed runs, read as plain
// successors, and the direct answer every arm is held to.
/// <summary>Seeded undirected multigraphs and the direct answer the predecessor contract holds every arm to.</summary>
public static class PredecessorGraphs
{
    /// <summary>The successor relation the contract's graphs are read through.</summary>
    public readonly struct UndirectedSuccessors(CompressedWeightedGraph<int> graph) : ISuccessors<int, EdgeTargets<int, int, CompressedWeightedEdges<int>>>
    {
        private readonly WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int> _plain = new(new(graph));

        /// <inheritdoc/>
        public EdgeTargets<int, int, CompressedWeightedEdges<int>> Successors(int vertex) => _plain.Successors(vertex);
    }

    /// <summary>A seeded undirected multigraph, every edge given both ways, loops and repeats allowed.</summary>
    /// <param name="random">The seed's stream.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="edgesPerVertex">How many undirected edges each vertex starts, on average.</param>
    /// <returns>The graph's successors.</returns>
    public static UndirectedSuccessors Undirected(Random random, int vertexCount, int edgesPerVertex)
    {
        var edges = new List<(int From, int To, int Weight)>();

        for (var edge = 0; edge < vertexCount * edgesPerVertex; edge++)
        {
            var (from, to) = (random.Next(vertexCount), random.Next(vertexCount));
            edges.Add((from, to, 1));
            edges.Add((to, from, 1));
        }

        return new(new CompressedWeightedGraph<int>(vertexCount, edges));
    }

    /// <summary>Every edge's source into a vertex, sorted, as many times as there are such edges.</summary>
    /// <param name="successors">The graph.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The sources.</returns>
    public static List<int> SourcesInto(UndirectedSuccessors successors, int vertexCount, int vertex) =>
        [.. Enumerable.Range(0, vertexCount).SelectMany(from => TargetsOf(successors, from).Where(to => to == vertex).Select(_ => from)).Order()];

    private static IEnumerable<int> TargetsOf(UndirectedSuccessors successors, int from)
    {
        var children = successors.Successors(from);

        return Enumerable.Range(0, children.Count).Select(children.Get);
    }
}
