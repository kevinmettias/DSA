using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// The sorted array map keeps its keys in order, so a key's position is its rank, and an absent key's position
// is the complement of where it would go. The contract suite holds the rest.
public sealed partial class SortedArrayMapTests
{
    [Fact]
    public void IndexOf_AnAbsentKey_IsTheComplementOfItsInsertionPoint()
    {
        var map = new SortedArrayMap<int, int>();
        map.Set(1, 0);
        map.Set(5, 0);

        Assert.Equal(~1, map.IndexOf(3));
    }

    [Fact]
    public void KeyAt_ReadsTheKeysInOrder()
    {
        var map = new SortedArrayMap<int, int>();
        map.Set(5, 0);
        map.Set(1, 0);

        Assert.Equal((1, 5), (map.KeyAt(0), map.KeyAt(1)));
    }

    [Fact]
    public void Set_AKeyAgain_ReplacesItsValue()
    {
        var map = new SortedArrayMap<int, int>();
        map.Set(1, 2);

        map.Set(1, 3);

        Assert.True(map.TryGetValue(1, out var value));
        Assert.Equal((3, 1), (value, map.Count));
    }

    [Fact]
    public void Clear_LeavesNoKey()
    {
        var map = new SortedArrayMap<int, int>();
        map.Set(1, 2);

        map.Clear();

        Assert.Equal(0, map.Count);
    }
}
