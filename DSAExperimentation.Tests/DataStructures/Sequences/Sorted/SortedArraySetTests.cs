using DSAExperimentation.DataStructures.Sequences.Sorted;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Sorted;

// The sorted array set keeps its members in order, so a rank is an index; a comparer may reverse the order. The
// contract suite holds the rest.
public sealed partial class SortedArraySetTests
{
    [Fact]
    public void Select_UnderAReversedComparer_ReadsTheGreatestFirst()
    {
        var set = new SortedArraySet<int>(Comparer<int>.Create((left, right) => right.CompareTo(left)));
        set.Insert(1);
        set.Insert(3);

        Assert.Equal(3, set.Select(0));
    }

    [Fact]
    public void RankOf_AnAbsentValue_CountsTheSmallerMembers()
    {
        var set = new SortedArraySet<int>();
        set.Insert(1);
        set.Insert(5);

        Assert.Equal(1, set.RankOf(3));
    }

    [Fact]
    public void Insert_ThenHas_IsTrue()
    {
        var set = new SortedArraySet<int>();

        set.Insert(4);

        Assert.True(set.Has(4));
    }

    [Fact]
    public void TryDelete_AnAbsentValue_IsFalse() => Assert.False(new SortedArraySet<int>().TryDelete(4));

    [Fact]
    public void TryGetMinimum_AnEmptySet_IsFalse() => Assert.False(new SortedArraySet<int>().TryGetMinimum(out _));

    [Fact]
    public void TryGetMaximum_AnEmptySet_IsFalse() => Assert.False(new SortedArraySet<int>().TryGetMaximum(out _));

    [Fact]
    public void Count_CountsTheMembers() => Assert.Equal(0, new SortedArraySet<int>().Count);
}
