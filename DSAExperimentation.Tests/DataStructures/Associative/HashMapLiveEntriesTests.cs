using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// The live view beside the snapshots: across random sets and removals it walks exactly the entries the
// snapshots and a dictionary model hold; its walk is refused once a key is added or removed, goes on
// through a value replaced in place, and reads the map as it is when walked rather than when taken; and
// walking it allocates nothing, where each snapshot read allocates a copy.
public sealed class HashMapLiveEntriesTests
{
    private const int Seed = 2026;
    private const int Operations = 4000;
    private const int KeyRange = 300;
    private const int CheckEvery = 97;
    private const int RepeatedWalks = 1000;
    private const int AllocationAllowanceBytes = 1024;
    private const int MeasuredBatches = 3;

    [Fact]
    public void LiveEntries_MatchTheSnapshotsAndTheModel()
    {
        var random = new Random(Seed);
        var map = new HashMap<int, int>();
        var model = new Dictionary<int, int>();

        for (var operation = 0; operation < Operations; operation++)
        {
            var key = random.Next(KeyRange);

            if (random.Next(3) == 0)
            {
                Assert.Equal(model.Remove(key), map.TryRemove(key));
            }
            else
            {
                map.Set(key, operation);
                model[key] = operation;
            }

            if (operation % CheckEvery == 0)
            {
                var live = Walk(map);

                Assert.Equal(map.Keys.Zip(map.Values), live);
                Assert.Equal(model.OrderBy(pair => pair.Key).Select(pair => (pair.Key, pair.Value)), live.OrderBy(entry => entry.Key));
            }
        }
    }

    [Fact]
    public void Clearing_EndsAWalk()
    {
        var map = MapOf(1, 2, 3);
        var walk = map.LiveEntries.GetEnumerator();

        Assert.True(walk.MoveNext());
        map.Clear();

        Assert.True(Throws(ref walk));
    }

    [Fact]
    public void AddingAKey_EndsAWalk()
    {
        var map = MapOf(1, 2, 3);
        var walk = map.LiveEntries.GetEnumerator();

        Assert.True(walk.MoveNext());
        map.Set(4, 40);

        Assert.True(Throws(ref walk));
    }

    [Fact]
    public void RemovingAKey_EndsAWalk()
    {
        var map = MapOf(1, 2, 3);
        var walk = map.LiveEntries.GetEnumerator();

        Assert.True(walk.MoveNext());
        Assert.True(map.TryRemove(3));

        Assert.True(Throws(ref walk));
    }

    // Removing a key the map does not hold changes nothing, so the walk goes on.
    [Fact]
    public void RemovingAnAbsentKey_LeavesAWalkGoing()
    {
        var map = MapOf(1, 2, 3);
        var walk = map.LiveEntries.GetEnumerator();

        Assert.True(walk.MoveNext());
        Assert.False(map.TryRemove(99));

        Assert.True(walk.MoveNext());
    }

    [Fact]
    public void ReplacingAValue_IsSeenByAWalkThatHasNotPassedIt()
    {
        var map = MapOf(1, 2, 3);
        var seen = new List<(int Key, int Value)>();
        var walk = map.LiveEntries.GetEnumerator();

        Assert.True(walk.MoveNext());
        seen.Add(walk.Current);

        foreach (var key in new[] { 1, 2, 3 })
        {
            map.Set(key, key * 100);
        }

        while (walk.MoveNext())
        {
            seen.Add(walk.Current);
        }

        Assert.Equal(3, seen.Count);
        Assert.All(seen.Skip(1), entry => Assert.Equal(entry.Key * 100, entry.Value));
    }

    // The view never goes stale: one taken before the map changes walks the map as it is when walked.
    [Fact]
    public void AViewTakenBeforeAChange_WalksTheMapAsItThenIs()
    {
        var map = MapOf(1, 2);
        var live = map.LiveEntries;

        map.Set(3, 30);
        Assert.True(map.TryRemove(1));

        var keys = new List<int>();

        foreach (var (key, _) in live)
        {
            keys.Add(key);
        }

        Assert.Equal(new[] { 2, 3 }, keys.Order());
    }

    [Fact]
    public void EmptyAndDefaultViews_WalkNothing()
    {
        Assert.Empty(Walk(new HashMap<int, int>()));
        Assert.False(default(HashMapLiveEntries<int, int>).GetEnumerator().MoveNext());
    }

    [Fact]
    public void Walking_AllocatesNothing_WhereASnapshotCopies()
    {
        var map = MapOf([.. Enumerable.Range(0, KeyRange)]);
        var total = SumKeys(map);

        // The least of three warmed batches: the best observed steady state, not a proof of none (ARCHITECTURE
        // 21.5). An allocation in every run fails it; one that recurs only now and then can hide in the least
        // batch. Batching absorbs one-off noise seen in the parallel suite, plausibly a tiered-JIT recompilation.
        var least = long.MaxValue;

        for (var batch = 0; batch < MeasuredBatches; batch++)
        {
            var walked = GC.GetAllocatedBytesForCurrentThread();

            for (var walk = 0; walk < RepeatedWalks; walk++)
            {
                total += SumKeys(map);
            }

            least = Math.Min(least, GC.GetAllocatedBytesForCurrentThread() - walked);
        }

        Assert.True(least < AllocationAllowanceBytes);

        var before = GC.GetAllocatedBytesForCurrentThread();
        total += map.Keys.Sum();
        Assert.True(GC.GetAllocatedBytesForCurrentThread() - before >= KeyRange * sizeof(int));
        Assert.NotEqual(0, total);
    }

    private static int SumKeys(HashMap<int, int> map)
    {
        var sum = 0;

        foreach (var (key, _) in map.LiveEntries)
        {
            sum += key;
        }

        return sum;
    }

    private static List<(int Key, int Value)> Walk(HashMap<int, int> map)
    {
        var entries = new List<(int Key, int Value)>();

        foreach (var entry in map.LiveEntries)
        {
            entries.Add(entry);
        }

        return entries;
    }

    // A ref struct cannot be captured by Assert.Throws' lambda, so the refusal is caught here.
    private static bool Throws(ref HashMapLiveEntriesEnumerator<int, int> walk)
    {
        try
        {
            walk.MoveNext();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    private static HashMap<int, int> MapOf(params int[] keys)
    {
        var map = new HashMap<int, int>();

        foreach (var key in keys)
        {
            map.Set(key, key * 10);
        }

        return map;
    }
}
