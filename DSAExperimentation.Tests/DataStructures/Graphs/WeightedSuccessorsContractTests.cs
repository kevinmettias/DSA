using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The weighted-successors law over integer vertices (IWeightedSuccessors; program S), held by every
// representation of one graph - the adjacency array of lists and the compressed runs: each vertex's out-edges are
// exactly the graph's edges from it, weight and target, in the order they were given.
public abstract class WeightedSuccessorsContractTests<TWeighted, TEdges>
    where TWeighted : struct, IWeightedSuccessors<int, TEdges, int>
    where TEdges : struct, IEdges<int, int>
{
    private const int Seed = 2026;
    private const int Graphs = 40;
    private const int LargestGraph = 20;

    [Fact]
    public void Successors_ForEveryVertex_AreItsEdgesInTheirOrder()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var vertexCount = random.Next(1, LargestGraph);
            var edges = Enumerable.Range(0, random.Next(vertexCount * 3)).Select(_ => (random.Next(vertexCount), random.Next(vertexCount), random.Next(100))).ToList();
            var weighted = Build(vertexCount, edges);

            for (var vertex = 0; vertex < vertexCount; vertex++)
            {
                var expected = edges.Where(edge => edge.Item1 == vertex).Select(edge => (edge.Item3, edge.Item2));
                var actual = weighted.Successors(vertex);

                Assert.Equal(expected, Enumerable.Range(0, actual.Count).Select(actual.Get));
            }
        }
    }

    // The representation under test, built from (from, to, weight) edges over vertices 0 to vertexCount - 1.
    protected abstract TWeighted Build(int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges);
}
