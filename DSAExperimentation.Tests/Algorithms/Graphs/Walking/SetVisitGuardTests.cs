using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Walking;

// One graph-safe guard over the vertex-set contract: it admits a vertex the first time and never again,
// whichever set holds what it has seen, and its copies share that set.
public sealed class SetVisitGuardTests
{
    [Fact]
    public void ShouldVisit_OverAHashSet_AdmitsEachNodeOnce()
    {
        var guard = new SetVisitGuard<TestNode, HashVertexSet<TestNode>>(new HashVertexSet<TestNode>());
        var node = new TestNode("A");

        Assert.True(guard.ShouldVisit(node));
        Assert.False(guard.ShouldVisit(node));
    }

    [Fact]
    public void ShouldVisit_OverADenseSet_AdmitsEachVertexOnce()
    {
        var vertices = new ArrayVertices<int>([1, 2, 3]);
        var guard = new SetVisitGuard<int, DenseVertexSet<int, ArrayVertices<int>>>(new DenseVertexSet<int, ArrayVertices<int>>(vertices));

        Assert.True(guard.ShouldVisit(2));
        Assert.False(guard.ShouldVisit(2));
        Assert.True(guard.ShouldVisit(1));
        Assert.True(guard.ShouldVisit(3));
    }

    [Fact]
    public void ShouldVisit_DistinguishesByIdentityNotByName()
    {
        var guard = new SetVisitGuard<TestNode, HashVertexSet<TestNode>>(new HashVertexSet<TestNode>());

        Assert.True(guard.ShouldVisit(new TestNode("A")));
        Assert.True(guard.ShouldVisit(new TestNode("A")));
    }

    [Fact]
    public void ShouldVisit_HonoursNodesAlreadyInTheSuppliedSet()
    {
        var seen = new TestNode("A");
        var guard = new SetVisitGuard<TestNode, HashVertexSet<TestNode>>(new HashVertexSet<TestNode>([seen]));

        Assert.False(guard.ShouldVisit(seen));
    }

    [Fact]
    public void ShouldVisit_SharesOneSetAcrossEveryCopyOfTheGuard()
    {
        // The guard and its set are structs, but the set's storage is behind a reference: a copy aliases
        // the same HashSet rather than duplicating it - that sharing is what stops a walk looping.
        var visited = new HashSet<TestNode>();
        var guard = new SetVisitGuard<TestNode, HashVertexSet<TestNode>>(new HashVertexSet<TestNode>(visited));
        var alias = guard;
        var node = new TestNode("A");

        Assert.True(guard.ShouldVisit(node));
        Assert.False(alias.ShouldVisit(node));
        Assert.Contains(node, visited);
    }
}
