using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Traversal.TopDown;
using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.Tests.Algorithms.Graphs.Traversal.TopDown.Fixtures;
using DSAExperimentation.Tests.Algorithms.Graphs.Walking.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Walking;

public sealed partial class TopDownWalkTests
{
    private static List<(string Path, int Depth, NodePosition Position)> Walk(TestNode root, int depth)
    {
        var recorded = new List<(string, int, NodePosition)>();

        TopDownWalk.Walk<
            TestNode, StaticGraphSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            NaturalChildOrder<TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            UnguardedVisit<TestNode>, RecordingPathHooks, RecordingPathHooks.PathSoFar>(
            root, new RecordingPathHooks.PathSoFar([root.Name], recorded), depth, default, new UnguardedVisit<TestNode>());

        return recorded;
    }

    [Fact]
    public void Walk_VisitsTheParentBeforeAnyOfItsChildren()
    {
        var visited = Walk(WalkGraphs.Tree(), 0);

        Assert.Equal(["A", "A/B", "A/B/D", "A/B/E", "A/C"], visited.Select(v => v.Path));
    }

    [Fact]
    public void Walk_HonoursTheStartingDepth()
    {
        var visited = Walk(new TestNode("A"), 5);

        Assert.Equal([("A", 5, NodePosition.Leaf)], visited);
    }

    [Fact]
    public void Walk_ClassifiesAChildlessNodeAsALeaf()
    {
        var visited = Walk(WalkGraphs.Tree(), 0);

        Assert.Equal(NodePosition.Leaf, visited.Single(v => v.Path == "A/C").Position);
    }

    [Fact]
    public void Walk_ClassifiesANodeWithChildrenAsInterior()
    {
        var visited = Walk(WalkGraphs.Tree(), 0);

        Assert.Equal(NodePosition.Interior, visited.Single(v => v.Path == "A/B").Position);
    }

    [Fact]
    public void Walk_TrackedGuardOnACycle_Terminates()
    {
        var root = WalkGraphs.Cycle();
        var recorded = new List<(string, int, NodePosition)>();

        TopDownWalk.Walk<
            TestNode, StaticGraphSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            NaturalChildOrder<TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            SetVisitGuard<TestNode, HashVertexSet<TestNode>>, RecordingPathHooks, RecordingPathHooks.PathSoFar>(
            root, new RecordingPathHooks.PathSoFar([root.Name], recorded), 0, default, new SetVisitGuard<TestNode, HashVertexSet<TestNode>>(new HashVertexSet<TestNode>([root])));

        Assert.Equal(["A", "A/B", "A/B/C"], recorded.Select(r => r.Item1));
    }

    [Fact]
    public void Walk_RespectsTheChildOrderWitness()
    {
        var root = WalkGraphs.Tree();
        var recorded = new List<(string, int, NodePosition)>();

        TopDownWalk.Walk<
            TestNode, StaticGraphSuccessors<TestTopology, TestNode, ListChildren<TestNode>>, ListChildren<TestNode>,
            ReverseChildOrder<TestNode, ListChildren<TestNode>>, ReversedChildren<TestNode, ListChildren<TestNode>>,
            UnguardedVisit<TestNode>, RecordingPathHooks, RecordingPathHooks.PathSoFar>(
            root, new RecordingPathHooks.PathSoFar([root.Name], recorded), 0, default, new UnguardedVisit<TestNode>());

        Assert.Equal(["A", "A/C", "A/B", "A/B/E", "A/B/D"], recorded.Select(r => r.Item1));
    }
}
