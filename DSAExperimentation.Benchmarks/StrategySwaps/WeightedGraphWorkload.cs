using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One seeded undirected weighted graph in both integer representations (program S): three edges per vertex, each
// given both ways with one weight, as the compressed runs and as the adjacency array of lists. Built while the
// workload is made, outside any timed call.
internal sealed class WeightedGraphWorkload(int vertexCount, CompressedWeightedGraph<int> compressed, List<(int Weight, int Target)>[] adjacency)
{
    private const int Seed = 2026;
    private const int EdgesPerVertex = 3;
    private const int HeaviestWeight = 1_000;

    public int VertexCount { get; } = vertexCount;

    public CompressedWeightedGraph<int> Compressed { get; } = compressed;

    public List<(int Weight, int Target)>[] Adjacency { get; } = adjacency;

    public static WeightedGraphWorkload Build(int vertexCount)
    {
        var random = new Random(Seed);
        var edges = new List<(int From, int To, int Weight)>();
        var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < vertexCount * EdgesPerVertex; edge++)
        {
            var (from, to, weight) = (random.Next(vertexCount), random.Next(vertexCount), random.Next(1, HeaviestWeight));
            edges.Add((from, to, weight));
            edges.Add((to, from, weight));
            adjacency[from].Add((weight, to));
            adjacency[to].Add((weight, from));
        }

        return new(vertexCount, new CompressedWeightedGraph<int>(vertexCount, edges), adjacency);
    }
}
