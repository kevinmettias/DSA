using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The reverse relation's law (IPredecessors; program S), held by every implementation - the reversal into lists, the
// compressed runs, the symmetric relation's own successors and the scan - over seeded undirected graphs with repeated
// edges and loops: a vertex's predecessors are exactly the vertices whose successors include it, as many times as the
// edges say. The graphs are undirected because the symmetric arm answers only for a symmetric relation.
public abstract class PredecessorsContractTests<TPredecessors, TParents>
    where TPredecessors : struct, IPredecessors<int, TParents>
    where TParents : struct, IChildren<int>
{
    private const int Seed = 1234;
    private const int Graphs = 12;
    private const int LargestVertexCount = 15;
    private const int EdgesPerVertex = 2;

    [Fact]
    public void Predecessors_EveryVertex_IsEveryEdgesSourceIntoIt()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < Graphs; graph++)
        {
            var vertexCount = random.Next(1, LargestVertexCount + 1);
            var successors = PredecessorGraphs.Undirected(random, vertexCount, EdgesPerVertex);
            var predecessors = Create(successors, vertexCount);

            Assert.All(Enumerable.Range(0, vertexCount), vertex =>
                Assert.Equal(PredecessorGraphs.SourcesInto(successors, vertexCount, vertex), Sorted(predecessors.Predecessors(vertex))));
        }
    }

    // The implementation under test over an undirected graph's successors.
    protected abstract TPredecessors Create(WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int> successors, int vertexCount);

    private static List<int> Sorted(TParents parents) => [.. Enumerable.Range(0, parents.Count).Select(parents.Get).Order()];
}
