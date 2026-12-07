using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Traversal.BreadthFirst;
using DSAExperimentation.Algorithms.Graphs.Traversal.DepthFirst;
using DSAExperimentation.Tests.Algorithms.Graphs.Traversal.BreadthFirst.Fixtures;
using DSAExperimentation.Tests.Algorithms.Graphs.Traversal.DepthFirst.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Traversal.BreadthFirst;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Traversal;

// Proves BinaryTreeTopology/BinaryTreeChildren correctly close the SAME generic
// engines DepthFirstTraversalTests, BreadthFirstTraversalTests and
// LevelGroupedBreadthFirstTraversalTests already exercise against
// TestTopology/ListChildren - same precedent as GridConnectedComponentsTests.cs
// sitting beside ConnectedComponentsTests.cs for a second concrete topology.
public sealed partial class BinaryTreeTraversalTests
{
    [Fact]
    public void Dfs_Enter_FiresInPreOrder()
    {
        var entered = new List<(int Value, int Depth)>();

        DepthFirstTraversal.Walk<
            BinaryTreeNode<int>,
            BinaryTreeTopology<int>,
            BinaryTreeChildren<int>,
            RecordingBinaryTreeEnterHooks<int>>(
            BinaryTreeTrees.Sample(), new RecordingBinaryTreeEnterHooks<int>(entered));

        Assert.Equal(
            new[] { 4, 2, 1, 3, 6, 7 },
            entered.Select(v => v.Value));
    }

    [Fact]
    public void Dfs_Exit_FiresInPostOrder()
    {
        var exited = new List<(int Value, int Depth)>();

        DepthFirstTraversal.Walk<
            BinaryTreeNode<int>,
            BinaryTreeTopology<int>,
            BinaryTreeChildren<int>,
            RecordingBinaryTreeExitHooks<int>>(
            BinaryTreeTrees.Sample(), new RecordingBinaryTreeExitHooks<int>(exited));

        Assert.Equal(
            new[] { 1, 3, 2, 7, 6, 4 },
            exited.Select(v => v.Value));
    }

    [Fact]
    public void LevelGrouped_GroupsNodesByLevel()
    {
        var levels = new List<(int Depth, List<int> Values)>();

        LevelGroupedBreadthFirstTraversal.Walk<
            BinaryTreeNode<int>,
            BinaryTreeTopology<int>,
            BinaryTreeChildren<int>,
            RecordingBinaryTreeLevelHooks<int>>(
            BinaryTreeTrees.Sample(), new RecordingBinaryTreeLevelHooks<int>(levels));

        Assert.Equal(3, levels.Count);

        Assert.Equal(0, levels[0].Depth);
        Assert.Equal(new[] { 4 }, levels[0].Values);

        Assert.Equal(1, levels[1].Depth);
        Assert.Equal(new[] { 2, 6 }, levels[1].Values);

        Assert.Equal(2, levels[2].Depth);
        Assert.Equal(new[] { 1, 3, 7 }, levels[2].Values);
    }
}
