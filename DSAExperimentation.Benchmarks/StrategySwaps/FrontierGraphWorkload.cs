using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One seeded undirected weighted graph of a given density as the compressed runs (program S): each vertex starting a
// number of edges, each given both ways with one weight, so a sparse graph's Dijkstra pops about as often as it
// decreases a key and a dense one decreases a key far more often than it pops. Built outside any timed call.
internal sealed class FrontierGraphWorkload(int vertexCount, CompressedWeightedGraph<int> graph)
{
    private const int Seed = 2026;
    private const int HeaviestWeight = 1_000;

    public int VertexCount { get; } = vertexCount;

    public CompressedWeightedGraph<int> Graph { get; } = graph;

    public static FrontierGraphWorkload Build(int vertexCount, int edgesPerVertex)
    {
        var random = new Random(Seed);
        var edges = new List<(int From, int To, int Weight)>();

        for (var edge = 0; edge < vertexCount * edgesPerVertex; edge++)
        {
            var (from, to, weight) = (random.Next(vertexCount), random.Next(vertexCount), random.Next(1, HeaviestWeight));
            edges.Add((from, to, weight));
            edges.Add((to, from, weight));
        }

        return new(vertexCount, new CompressedWeightedGraph<int>(vertexCount, edges));
    }
}
