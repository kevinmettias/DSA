using DSAExperimentation.Mechanisms.Reclamation;

namespace DSAExperimentation.Tests.Mechanisms.Reclamation;

// W17: mark-sweep reclaims exactly unreachable modeled objects; reference counting frees the
// acyclic-dead and leaves a mutual cycle leaked; the generational collector reclaims nursery-only
// garbage without scanning old-generation objects.
public sealed class W17ReclamationTests
{
    [Fact]
    public void MarkSweep_DropsExactlyUnreachable()
    {
        var graph = new ModeledObjectGraph();
        graph.AddRoot(1);
        graph.AddReference(1, 2);
        graph.AddReference(2, 3);
        graph.AddObject(4);
        graph.AddReference(4, 5);
        graph.AddObject(5);

        var reclaimed = MarkSweepCollector.Collect(graph);

        Assert.Equal([4, 5], reclaimed);
    }

    [Fact]
    public void ReferenceCounting_FreesAcyclicDeadAndLeaksCycle()
    {
        var collector = new ReferenceCountingCollector();
        collector.AddObject(1);
        collector.AddObject(2);
        collector.AddReference(1, 2);
        collector.AddRoot(1);

        Assert.Equal([1, 2], collector.RemoveRoot(1));
        Assert.Equal(0, collector.CountOf(1));

        collector.AddObject(3);
        collector.AddObject(4);
        collector.AddReference(3, 4);
        collector.AddReference(4, 3);
        collector.AddRoot(3);

        Assert.Empty(collector.RemoveRoot(3));
        Assert.Equal(1, collector.CountOf(3));
        Assert.Equal(1, collector.CountOf(4));
    }

    [Fact]
    public void ReferenceCounting_CountsEachOfTwoReferencesToOneTarget()
    {
        var collector = new ReferenceCountingCollector();
        collector.AddRoot(1);
        collector.AddReference(1, 2);
        collector.AddReference(1, 2);

        Assert.Equal(2, collector.CountOf(2));
        Assert.Empty(collector.RemoveReference(1, 2));
        Assert.Equal([2], collector.RemoveReference(1, 2));

        collector.AddReference(1, 3);
        collector.AddReference(1, 3);
        Assert.Equal([1, 3], collector.RemoveRoot(1));
    }

    [Fact]
    public void ReferenceCounting_KeepsARootedObjectWhenItsFreedReferrerIsClearedAgain()
    {
        var collector = new ReferenceCountingCollector();
        collector.AddRoot(1);
        collector.AddRoot(2);
        collector.AddReference(1, 2);

        Assert.Equal([1], collector.RemoveRoot(1));
        Assert.Empty(collector.RemoveReference(1, 2));
        Assert.Empty(collector.RemoveRoot(1));
        Assert.Equal(1, collector.CountOf(2));
    }

    [Fact]
    public void ReferenceCounting_IgnoresTheRemovalOfARootThatWasNeverAdded()
    {
        var collector = new ReferenceCountingCollector();
        collector.AddRoot(1);
        collector.AddReference(1, 2);

        Assert.Empty(collector.RemoveRoot(2));
        Assert.Equal(1, collector.CountOf(2));
    }

    [Fact]
    public void GenerationalCollector_ReclaimsNurseryWithoutTouchingOld()
    {
        var collector = new GenerationalCollector();
        collector.Allocate(1);
        collector.Allocate(2);
        collector.Allocate(3);
        collector.Promote(1);
        collector.AddRoot(1);
        collector.AddEdge(1, 2);

        var reclaimed = collector.CollectNursery();

        Assert.Equal([3], reclaimed);
        Assert.True(collector.IsOld(1));
    }

    [Fact]
    public void GenerationalCollector_UsesWriteBarrierRememberedSetAndRoots()
    {
        var collector = new GenerationalCollector();
        collector.Allocate(10);
        collector.Allocate(11);
        collector.Allocate(12);
        collector.Promote(10);
        collector.AddEdge(10, 11);
        collector.AddRoot(12);
        collector.AddEdge(12, 11);

        Assert.Equal(1, collector.RememberedEdgeCount);
        Assert.Empty(collector.CollectNursery());
        Assert.False(collector.IsOld(11));

        collector.Allocate(13);
        collector.AddEdge(10, 13);
        collector.Allocate(14);
        collector.Promote(13);
        var reclaimed = collector.CollectNursery();
        Assert.Equal([14], reclaimed);
        Assert.True(collector.IsOld(13));
    }
}
