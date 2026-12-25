using DSAExperimentation.Relations.Joins;
using DSAExperimentation.Transitions.Histories;

namespace DSAExperimentation.Tests.Relations.Joins;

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
        var store = new MvccStore<string, string>();
        var writer = store.Begin();
        writer.Set("k", "first");
        Assert.True(writer.TryCommit());
        var reader = store.Begin();
        var later = store.Begin();
        later.Set("k", "second");
        Assert.True(later.TryCommit());

        Assert.True(reader.TryGet("k", out var value));
        Assert.Equal("first", value);
        Assert.True(store.Begin().TryGet("k", out var fresh));
        Assert.Equal("second", fresh);
    }

    // Two transactions each add one to a counter they both read as 10. Snapshot isolation has to refuse the
    // second commit, since installing it would lose the first increment.
    [Fact]
    public void Mvcc_AbortsTheSecondOfTwoConcurrentWritersOfAKey()
    {
        var store = new MvccStore<string, int>();
        var setup = store.Begin();
        setup.Set("counter", 10);
        setup.Set("other", 0);
        Assert.True(setup.TryCommit());

        var first = store.Begin();
        var second = store.Begin();
        var elsewhere = store.Begin();
        first.Set("counter", 11);
        second.Set("counter", 11);
        second.Set("other", 1);
        elsewhere.Set("other", 2);

        Assert.True(first.TryCommit());
        Assert.False(second.TryCommit());
        Assert.True(elsewhere.TryCommit());

        var retry = store.Begin();
        Assert.True(retry.TryGet("counter", out var counter));
        Assert.Equal(11, counter);
        Assert.True(retry.TryGet("other", out var other));
        Assert.Equal(2, other);
        retry.Delete("counter");
        Assert.False(retry.TryGet("counter", out _));
        Assert.True(retry.TryCommit());
        Assert.False(store.Begin().TryGet("counter", out _));
    }

    [Fact]
    public void Mvcc_FinishedTransaction_IsRefused()
    {
        var store = new MvccStore<string, int>();
        var done = store.Begin();
        done.Set("k", 1);
        Assert.True(done.TryCommit());

        Assert.Throws<InvalidOperationException>(() => done.TryGet("k", out _));
        Assert.Throws<InvalidOperationException>(() => done.Set("k", 2));
        Assert.Throws<InvalidOperationException>(() => done.Delete("k"));
        Assert.Throws<InvalidOperationException>(() => done.TryCommit());
        Assert.True(store.Begin().TryGet("k", out var kept));
        Assert.Equal(1, kept);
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
        var table = new TwoPhaseLockTable<string>();
        var (first, second, third) = (table.Begin(), table.Begin(), table.Begin());

        Assert.True(first.TryAcquire("A", LockMode.Exclusive));
        Assert.True(first.TryAcquire("A", LockMode.Shared));
        Assert.False(second.TryAcquire("A", LockMode.Shared));
        Assert.True(second.TryAcquire("B", LockMode.Shared));
        Assert.True(third.TryAcquire("B", LockMode.Shared));
        Assert.False(second.TryAcquire("B", LockMode.Exclusive));

        var releasing = first.StartReleasing();
        Assert.False(second.TryAcquire("A", LockMode.Shared));
        Assert.True(releasing.Release("A"));
        Assert.False(releasing.Release("A"));
        Assert.True(second.TryAcquire("A", LockMode.Shared));
        Assert.Throws<InvalidOperationException>(() => first.TryAcquire("C", LockMode.Shared));
        Assert.Throws<InvalidOperationException>(() => first.StartReleasing());
    }

    // Four transactions touch three items in an order drawn at random and go on only when the table gives the lock.
    // Whatever got through can be put in an order without a conflict, and some of the schedules drawn could not have
    // been without the locks.
    [Fact]
    public void TwoPhaseLocking_LetsOnlySerializableSchedulesThrough()
    {
        var random = new Random(22);
        var refusedWithoutLocks = 0;

        for (var trial = 0; trial < 300; trial++)
        {
            var table = new TwoPhaseLockTable<int>();
            var growing = Enumerable.Range(0, 4).Select(_ => table.Begin()).ToArray();
            var finished = new bool[4];
            var held = Enumerable.Range(0, 4).Select(_ => new HashSet<int>()).ToArray();
            List<ScheduleOperation> asked = [];
            List<ScheduleOperation> allowed = [];

            for (var step = 0; step < 24; step++)
            {
                var who = random.Next(4);
                var item = random.Next(3);
                var writes = random.Next(2) == 0;
                var operation = new ScheduleOperation($"T{who}", $"{item}", writes);
                asked.Add(operation);

                if (finished[who])
                {
                    continue;
                }

                if (growing[who].TryAcquire(item, writes ? LockMode.Exclusive : LockMode.Shared))
                {
                    held[who].Add(item);
                    allowed.Add(operation);
                }

                if (held[who].Count > 0 && random.Next(4) == 0)
                {
                    var releasing = growing[who].StartReleasing();
                    Assert.All(held[who], taken => Assert.True(releasing.Release(taken)));
                    finished[who] = true;
                }
            }

            Assert.True(Serializability.IsConflictSerializable([.. allowed]));
            refusedWithoutLocks += Serializability.IsConflictSerializable([.. asked]) ? 0 : 1;
        }

        Assert.InRange(refusedWithoutLocks, 200, 300);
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
