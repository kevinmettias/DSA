using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// The live view's walk as a stored value (C1): a position resumed step by step visits the entries the
// live view visits, in its order; copies of a position advance independently; resuming after a key was
// added throws, as the live walk does, while replacing a value does not and is read.
public sealed class HashMapPositionTests
{
    private const int Keys = 200;

    [Fact]
    public void AResumedPosition_VisitsWhatTheLiveViewVisits_InItsOrder()
    {
        var map = Filled();
        var live = new List<int>();

        foreach (var (key, _) in map.LiveEntries)
        {
            live.Add(key);
        }

        var resumed = new List<int>();
        var position = map.StartPosition();

        while (map.TryAdvance(ref position, out var key, out var value))
        {
            Assert.Equal(key * 10, value);
            resumed.Add(key);
        }

        Assert.Equal(live, resumed);
        Assert.False(map.TryAdvance(ref position, out _, out _));
    }

    [Fact]
    public void CopiesOfAPosition_AdvanceIndependently()
    {
        var map = Filled();
        var first = map.StartPosition();
        _ = map.TryAdvance(ref first, out var firstKey, out _);
        var copy = first;

        _ = map.TryAdvance(ref first, out var secondKey, out _);
        _ = map.TryAdvance(ref copy, out var copysKey, out _);

        Assert.NotEqual(firstKey, secondKey);
        Assert.Equal(secondKey, copysKey);
    }

    [Fact]
    public void AddingAKey_EndsAStoredWalk()
    {
        var map = Filled();
        var position = map.StartPosition();
        _ = map.TryAdvance(ref position, out _, out _);

        map.Set(Keys + 1, 0);

        Assert.Throws<InvalidOperationException>(() => map.TryAdvance(ref position, out _, out _));
    }

    [Fact]
    public void ReplacingAValue_KeepsAStoredWalkGoing_AndIsRead()
    {
        var map = Filled();
        var position = map.StartPosition();
        _ = map.TryAdvance(ref position, out _, out _);
        var peek = position;
        _ = map.TryAdvance(ref peek, out var nextKey, out _);

        map.Set(nextKey, -1);

        Assert.True(map.TryAdvance(ref position, out var key, out var value));
        Assert.Equal((nextKey, -1), (key, value));
    }

    private static HashMap<int, int> Filled()
    {
        var map = new HashMap<int, int>();

        for (var key = 0; key < Keys; key++)
        {
            map.Set(key, key * 10);
        }

        return map;
    }
}
