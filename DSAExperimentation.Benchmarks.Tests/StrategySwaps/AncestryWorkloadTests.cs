using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The ancestry workload: a tour over every node, one pair per node, each naming two nodes of the tree, and a chain
// laid out one node per level.
public sealed partial class AncestryWorkloadTests
{
    private const int Nodes = 64;

    public static TheoryData<RootedTreeShape> Shapes { get; } = [RootedTreeShape.Random, RootedTreeShape.Chain];

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Build_TheTourCoversEveryNode(RootedTreeShape shape) => Assert.Equal(Nodes, AncestryWorkload.Build(shape, Nodes).Tour.NodeCount);

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Build_OnePairPerNode_EachInsideTheTree(RootedTreeShape shape)
    {
        var pairs = AncestryWorkload.Build(shape, Nodes).Pairs;

        Assert.Equal(Nodes, pairs.Length);
        Assert.All(pairs, pair => Assert.True(pair.First is >= 0 and < Nodes && pair.Second is >= 0 and < Nodes));
    }

    [Fact]
    public void Build_Chain_EachNodeIsTheChildOfTheOneBefore()
    {
        var tour = AncestryWorkload.Build(RootedTreeShape.Chain, Nodes).Tour;

        Assert.All(Enumerable.Range(1, Nodes - 1), node => Assert.Equal(node - 1, tour.ParentOf(node)));
    }
}
