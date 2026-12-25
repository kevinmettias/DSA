using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// A linked reading's nodes read back as their labels, in order.
public sealed partial class LinkedNodeLabelsTests
{
    private const int First = 7;

    private const int Second = 3;

    [Fact]
    public void Of_Nodes_AreTheirValuesInOrder() =>
        Assert.Equal([First, Second], LinkedNodeLabels.Of([new BinaryTreeNode<int>(First), new BinaryTreeNode<int>(Second)]));
}
