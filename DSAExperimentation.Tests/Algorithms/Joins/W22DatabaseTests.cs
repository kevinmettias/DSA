using DSAExperimentation.Algorithms.Joins;
using DSAExperimentation.Mechanisms.Transactions;

namespace DSAExperimentation.Tests.Algorithms.Joins;

// W22 databases: all join strategies match nested-loop; join ordering DP matches brute force; MVCC
// snapshots isolate later commits; conflict graphs discriminate cyclic and acyclic schedules.
public sealed class W22DatabaseTests
{
    [Fact]
    public void JoinsAndJoinOrdering_MatchBaselines()
    {
        (int Key, string Value)[] left = [(1, "a"), (2, "b"), (2, "c")];
        (int Key, string Value)[] right = [(2, "x"), (1, "y"), (3, "z")];
        var baseline = JoinAlgorithms.NestedLoop(left, right);

        Assert.Equal(baseline, JoinAlgorithms.HashJoin(left, right));
        Assert.Equal(baseline, JoinAlgorithms.MergeJoin(left, right));
        Assert.Equal(3, baseline.Count);

        int[] sizes = [100, 5, 20];
        Assert.Equal(JoinAlgorithms.BruteForceJoinCost(sizes), JoinAlgorithms.OptimalJoinCost(sizes));
    }

    [Fact]
    public void Mvcc_SnapshotDoesNotLeakLaterCommit()
    {
        var store = new MvccStore();
        var writer = store.Begin();
        store.Set(writer, "k", "first");
        store.Commit(writer);
        var reader = store.Begin();
        var later = store.Begin();
        store.Set(later, "k", "second");
        store.Commit(later);

        Assert.True(store.TryGet(reader, "k", out var value));
        Assert.Equal("first", value);
        var fresh = store.Begin();
        Assert.True(store.TryGet(fresh, "k", out var freshValue));
        Assert.Equal("second", freshValue);
    }

    [Fact]
    public void Serializability_DetectsConflictCycle()
    {
        ScheduleOperation[] cyclic =
        [
            new("T1", "A", false),
            new("T2", "A", true),
            new("T2", "B", false),
            new("T1", "B", true),
        ];
        ScheduleOperation[] acyclic =
        [
            new("T1", "A", true),
            new("T2", "A", false),
            new("T2", "B", true),
        ];

        Assert.False(Serializability.IsConflictSerializable(cyclic));
        Assert.True(Serializability.IsConflictSerializable(acyclic));
    }

    [Fact]
    public void TwoPhaseLocking_EnforcesConflictsAndShrinkingPhase()
    {
        var manager = new TwoPhaseLockManager();

        Assert.True(manager.TryAcquire("T1", "A", exclusive: true));
        Assert.False(manager.TryAcquire("T2", "A", exclusive: false));
        Assert.True(manager.TryAcquire("T2", "B", exclusive: false));
        Assert.True(manager.TryAcquire("T3", "B", exclusive: false));
        Assert.False(manager.TryAcquire("T2", "B", exclusive: true));

        manager.Release("T1", "A");
        Assert.True(manager.IsShrinking("T1"));
        Assert.True(manager.TryAcquire("T2", "A", exclusive: false));
        Assert.Throws<InvalidOperationException>(() => manager.TryAcquire("T1", "C", exclusive: false));
    }
}
