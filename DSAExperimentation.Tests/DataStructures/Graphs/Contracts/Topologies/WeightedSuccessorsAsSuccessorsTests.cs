using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Topologies;

public sealed partial class WeightedSuccessorsAsSuccessorsTests
{
    [Fact]
    public void Successors_KeepsEachTargetInTheEdgesOrderAndDropsItsData()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();
        var weighted = new StaticWeightedSuccessors<
            WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>();
        var projected = new WeightedSuccessorsAsSuccessors<
            WeightedNode,
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            ListEdges<WeightedNode, int>,
            int>(weighted);

        var children = projected.Successors(a);

        Assert.Equal(Targets(WeightedTopology.GetEdges(a)), Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Successors_ALeaf_IsEmpty()
    {
        var (_, _, _, d) = WeightedGraphs.SampleGraph();
        var projected = new WeightedSuccessorsAsSuccessors<
            WeightedNode,
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            ListEdges<WeightedNode, int>,
            int>(default);

        Assert.Equal(0, projected.Successors(d).Count);
    }

    private static WeightedNode[] Targets(ListEdges<WeightedNode, int> edges) =>
        Enumerable.Range(0, edges.Count).Select(index => edges.Get(index).Target).ToArray();
}
