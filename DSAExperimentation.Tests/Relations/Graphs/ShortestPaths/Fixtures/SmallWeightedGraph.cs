using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Adjacency;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Fixtures;

// A graph small enough to answer for by relaxing every edge until nothing changes, which is what the searches are
// compared with.
internal sealed class SmallWeightedGraph(int vertexCount, (int From, int To, int Weight)[] edges)
{
    public int VertexCount => vertexCount;

    public IReadOnlyList<(int From, int To, int Weight)> Edges => edges;

    public CompressedWeightedSuccessors<int> Forward => new(new CompressedWeightedGraph<int>(vertexCount, edges));

    public static SmallWeightedGraph Random(Random random, int mostVertices = 8, int lightest = 0)
    {
        var vertexCount = random.Next(2, mostVertices + 1);
        return new(
            vertexCount,
            [.. Enumerable.Range(0, random.Next(1, 3 * vertexCount))
                .Select(_ => (random.Next(vertexCount), random.Next(vertexCount), random.Next(lightest, 10)))]);
    }

    // The distance of every vertex to the target, none where there is no way.
    public int?[] DistancesTo(int target)
    {
        var distances = new int?[vertexCount];
        distances[target] = 0;

        for (var pass = 0; pass < vertexCount; pass++)
        {
            foreach (var (from, to, weight) in edges)
            {
                distances[from] = distances[to] + weight < (distances[from] ?? int.MaxValue) ? distances[to] + weight : distances[from];
            }
        }

        return distances;
    }

    // The length of a way over the lightest edges between its vertices. A step without an edge throws.
    public int LengthOf(IReadOnlyList<int> way) =>
        way.Zip(way.Skip(1)).Sum(step => edges.Where(edge => (edge.From, edge.To) == step).Min(edge => edge.Weight));
}
