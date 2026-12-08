using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Tries;

// The hashed stores' rank fetch walks the map's live view (round 7, G7): every rank names a distinct
// child, the ranks cover every child, a node-generic store's ranks follow its own snapshot's order, and
// sweeping a node's children rank by rank allocates nothing - where the snapshot walk it replaced copied
// every child on each fetch.
public sealed class HashedChildrenRankTests
{
    private const int ChildCount = 40;
    private const int Sweeps = 200;
    private const int AllocationAllowanceBytes = 1024;
    private const int MeasuredBatches = 3;

    [Fact]
    public void HashedChildren_RanksCoverEveryChildOnce_AndAllocateNothing()
    {
        var root = new TrieNode<HashedChildren<int>, int>();
        var added = Enumerable.Range(0, ChildCount).Select(offset => root.Children.GetOrAddChildFor((char)('A' + offset))).ToList();

        var ranked = Enumerable.Range(0, ChildCount).Select(root.Children.ChildOfRank).ToList();

        Assert.Equal(ChildCount, ranked.ToHashSet(ReferenceEqualityComparer.Instance).Count);
        Assert.Equivalent(added, ranked);
        Assert.True(SweepAllocations(() => root.Children.ChildOfRank(ChildCount - 1)) < AllocationAllowanceBytes);
    }

    [Fact]
    public void HashedNodeChildren_RanksFollowItsSnapshotOrder_AndAllocateNothing()
    {
        var store = HashedNodeChildren<Leaf>.Empty();

        for (var offset = 0; offset < ChildCount; offset++)
        {
            store.GetOrAddChildFor((char)('a' + offset));
        }

        Assert.Equal(store.Nodes, Enumerable.Range(0, ChildCount).Select(store.ChildOfRank));
        Assert.True(SweepAllocations(() => store.ChildOfRank(ChildCount - 1)) < AllocationAllowanceBytes);
    }

    private static long SweepAllocations(Func<object> fetch)
    {
        _ = fetch();
        // The least of three measured batches: the tiered JIT can charge a recompilation to the thread during
        // one of them when the suite runs in parallel, while a real allocation would show in every batch.
        var least = long.MaxValue;

        for (var batch = 0; batch < MeasuredBatches; batch++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();

            for (var sweep = 0; sweep < Sweeps; sweep++)
            {
                _ = fetch();
            }

            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - before);
        }

        return least;
    }

    // A node class of the test's own, which is what HashedNodeChildren exists for.
    private sealed class Leaf : ITrieNode<Leaf, HashedNodeChildren<Leaf>>
    {
        private HashedNodeChildren<Leaf> _children = HashedNodeChildren<Leaf>.Empty();

        public ref HashedNodeChildren<Leaf> Children => ref _children;

        public static Leaf New() => new();
    }
}
