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
        Assert.True(store.TryCommit(writer));
        var reader = store.Begin();
        var later = store.Begin();
        store.Set(later, "k", "second");
        Assert.True(store.TryCommit(later));

        Assert.True(store.TryGet(reader, "k", out var value));
        Assert.Equal("first", value);
        var fresh = store.Begin();
        Assert.True(store.TryGet(fresh, "k", out var freshValue));
        Assert.Equal("second", freshValue);
    }

    // Two transactions each add one to a counter they both read as 10. Snapshot isolation has to refuse the
    // second commit, since installing it would lose the first increment.
    [Fact]
    public void Mvcc_AbortsTheSecondOfTwoConcurrentWritersOfAKey()
    {
        var store = new MvccStore();
        var setup = store.Begin();
        store.Set(setup, "counter", "10");
        store.Set(setup, "other", "0");
        Assert.True(store.TryCommit(setup));

        var first = store.Begin();
        var second = store.Begin();
        var elsewhere = store.Begin();
        store.Set(first, "counter", "11");
        store.Set(second, "counter", "11");
        store.Set(second, "other", "1");
        store.Set(elsewhere, "other", "2");

        Assert.True(store.TryCommit(first));
        Assert.False(store.TryCommit(second));
        Assert.True(store.TryCommit(elsewhere));

        var retry = store.Begin();
        Assert.True(store.TryGet(retry, "counter", out var counter));
        Assert.Equal("11", counter);
        Assert.True(store.TryGet(retry, "other", out var other));
        Assert.Equal("2", other);
        store.Delete(retry, "counter");
        Assert.True(store.TryCommit(retry));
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

    // The first join reads 100,000 · 100,000 pairs, which no 32-bit number holds.
    [Fact]
    public void JoinOrdering_CountsPairsBeyondThirtyTwoBits()
    {
        Assert.Equal(10_000_100_000L, JoinAlgorithms.BruteForceJoinCost([100_000, 100_000]));

        int[] sizes = [300_000, 100_000, 200_000, 70_000];
        Assert.Equal(JoinAlgorithms.BruteForceJoinCost(sizes), JoinAlgorithms.OptimalJoinCost(sizes));
    }

    [Fact]
    public void JoinOrdering_RefusesNoRelations()
    {
        Assert.Throws<ArgumentException>(() => JoinAlgorithms.BruteForceJoinCost([]));
        Assert.Throws<ArgumentException>(() => JoinAlgorithms.OptimalJoinCost([]));
    }
}
