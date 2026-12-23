using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// W3 persistent structures: updating a HAMT version leaves the old version intact and shares
// untouched trie nodes; remove restores lookup behavior. RRB append and slice return new versions
// with the old version unchanged, share untouched nodes, and satisfy IRandomAccessSequence.
public sealed class PersistentStructuresTests
{
    [Fact]
    public void PersistentHashMap_PreservesOldVersionAndSharesNodes()
    {
        var empty = PersistentHashMap<string, int>.Empty;
        var first = empty.Set("a", 1);
        var second = first.Set("b", 2);
        var third = second.Set("a", 10);

        Assert.Equal(1, first.Count);
        Assert.True(first.TryGetValue("a", out var firstValue));
        Assert.Equal(1, firstValue);
        Assert.False(first.TryGetValue("b", out _));
        Assert.Equal(2, second.Count);
        Assert.True(second.TryGetValue("a", out var secondValue));
        Assert.Equal(1, secondValue);
        Assert.True(second.TryGetValue("b", out var bValue));
        Assert.Equal(2, bValue);
        Assert.True(third.TryGetValue("a", out var updated));
        Assert.Equal(10, updated);
        Assert.True(second.SharedNodeCount(third) > 0);

        var removed = third.Remove("a");
        Assert.False(removed.TryGetValue("a", out _));
        Assert.True(third.TryGetValue("a", out _));
        Assert.True(removed.TryGetValue("b", out var remaining));
        Assert.Equal(2, remaining);
    }

    [Fact]
    public void RrbVector_PreservesOldVersionSharesNodesAndSlices()
    {
        var original = RrbVector<int>.Empty;

        for (var value = 0; value < 20; value++)
        {
            original = original.Append(value);
        }

        var appended = original.Append(20);
        var slice = original.Slice(5, 10);

        Assert.Equal(20, original.Length);
        Assert.Equal(21, appended.Length);
        Assert.Equal(19, original.Get(19));
        Assert.Equal(20, appended.Get(20));
        Assert.Equal(10, slice.Length);
        Assert.Equal(5, slice.Get(0));
        Assert.Equal(14, slice.Get(9));
        Assert.True(original.SharedNodeCount(appended) > 0);
        Assert.True(original.SharedNodeCount(slice) > 0);

        IRandomAccessSequence<int> sequence = appended;
        Assert.Equal(21, sequence.Length);
        Assert.Equal(12, sequence.Get(12));
    }

    [Fact]
    public void RrbVector_ConcatAndPrependShareChunksAndTrackRelaxedSizes()
    {
        var first = RrbVector<int>.Empty;
        var second = RrbVector<int>.Empty;
        for (var value = 0; value < 10; value++)
        {
            first = first.Append(value);
            second = second.Append(value + 100);
        }

        var concatenated = first.Concat(second);
        Assert.Equal(20, concatenated.Length);
        Assert.Equal(0, concatenated.Get(0));
        Assert.Equal(9, concatenated.Get(9));
        Assert.Equal(100, concatenated.Get(10));
        Assert.Equal(109, concatenated.Get(19));
        Assert.True(first.SharedNodeCount(concatenated) > 0);
        Assert.Equal(20, concatenated.RelaxedChunkSizes.Sum());
        Assert.True(concatenated.RelaxedChunkSizes.Count > 1);

        var prepended = first.Prepend(-1);
        Assert.Equal(11, prepended.Length);
        Assert.Equal(-1, prepended.Get(0));
        Assert.Equal(0, prepended.Get(1));
        Assert.Equal(9, prepended.Get(10));
    }
}
