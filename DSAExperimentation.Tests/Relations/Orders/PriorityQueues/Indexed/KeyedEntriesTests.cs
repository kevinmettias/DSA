using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

namespace DSAExperimentation.Tests.Relations.Orders.PriorityQueues.Indexed;

// The buffer that makes an ordinary heap an indexed one: whoever writes its entries, it says where each key now is.
public sealed partial class KeyedEntriesTests
{
    [Fact]
    public void PositionOf_AfterEntriesTradedPlaces_IsWhereEachKeyIs()
    {
        var entries = Held("a", "b", "c");

        var (first, last) = (entries.Get(0), entries.Get(2));
        entries.Set(0, last);
        entries.Set(2, first);

        Assert.Equal((2, 1, 0), (entries.PositionOf("a"), entries.PositionOf("b"), entries.PositionOf("c")));
    }

    [Fact]
    public void Forget_AKeyWhoseEntryWasTakenOut_IsNoLongerHeld()
    {
        var entries = Held("a", "b");

        entries.RemoveLast();
        entries.Forget("b");

        Assert.Equal((1, true, false), (entries.Count, entries.Contains("a"), entries.Contains("b")));
    }

    [Fact]
    public void PositionOf_AKeyNotHeld_Throws() => Assert.Throws<ArgumentException>(() => Held("a").PositionOf("b"));

    [Fact]
    public void RequireAbsent_AHeldKey_Throws()
    {
        var entries = Held("a");
        entries.RequireAbsent("b");

        Assert.Throws<ArgumentException>(() => entries.RequireAbsent("a"));
    }

    [Fact]
    public void Clear_LeavesNoKeyHeld()
    {
        var entries = Held("a", "b");

        entries.Clear();

        Assert.Equal((0, false, false), (entries.Count, entries.Contains("a"), entries.Contains("b")));
    }

    private static KeyedEntries<string, int, FixedIndexedBuffer<(string Key, int Priority)>, HashVertexMap<string, int>> Held(params string[] keys)
    {
        var entries = new KeyedEntries<string, int, FixedIndexedBuffer<(string Key, int Priority)>, HashVertexMap<string, int>>(
            new(new (string, int)[keys.Length]), new());

        for (var at = 0; at < keys.Length; at++)
        {
            entries.Add((keys[at], at));
        }

        return entries;
    }
}
