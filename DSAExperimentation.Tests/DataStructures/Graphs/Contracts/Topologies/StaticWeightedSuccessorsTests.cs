using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

public sealed partial class StaticWeightedSuccessorsTests
{
    [Fact]
    public void Successors_AnExistingWeightedWitness_CarriesItsEdgesUnchanged()
    {
        var (a, b, _, _) = WeightedGraphs.SampleGraph();
        var carried = new StaticWeightedSuccessors<
            WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>();

        var expected = WeightedTopology.GetEdges(a);
        var actual = carried.Successors(a);

        Assert.Equal(EdgeTuples(expected), EdgeTuples(actual));
    }

    [Fact]
    public void Successors_ALeaf_IsEmpty() =>
        Assert.Equal(0, new StaticWeightedSuccessors<
            WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>().Successors(EdgeTarget()).Count);

    private static WeightedNode EdgeTarget()
    {
        var (_, _, _, d) = WeightedGraphs.SampleGraph();

        return d;
    }

    private static (int Data, WeightedNode Target)[] EdgeTuples(ListEdges<WeightedNode, int> edges) =>
        Enumerable.Range(0, edges.Count).Select(edges.Get).ToArray();
}
