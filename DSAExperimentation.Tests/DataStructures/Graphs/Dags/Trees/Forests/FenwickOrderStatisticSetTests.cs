using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// The Fenwick counts hold integers of a bounded universe: inserting one outside is refused, and outside it no
// value is a member and every value's rank is the count of members below. The contract suite holds the rest.
public sealed partial class FenwickOrderStatisticSetTests
{
    private const int Universe = 8;

    [Fact]
    public void Insert_AValueOutsideTheUniverse_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FenwickOrderStatisticSet(Universe).Insert(Universe));

    [Fact]
    public void Has_AValueOutsideTheUniverse_IsFalse() => Assert.False(new FenwickOrderStatisticSet(Universe).Has(-1));

    [Fact]
    public void RankOf_AValueAboveTheUniverse_IsTheCount()
    {
        var set = new FenwickOrderStatisticSet(Universe);
        set.Insert(2);
        set.Insert(6);

        Assert.Equal(2, set.RankOf(Universe + 5));
    }

    [Fact]
    public void Select_TheSecondRank_IsTheSecondSmallestMember()
    {
        var set = new FenwickOrderStatisticSet(Universe);
        set.Insert(6);
        set.Insert(2);

        Assert.Equal(6, set.Select(1));
    }

    [Fact]
    public void TryDelete_AMember_LeavesItAbsent()
    {
        var set = new FenwickOrderStatisticSet(Universe);
        set.Insert(3);

        Assert.True(set.TryDelete(3));
        Assert.False(set.Has(3));
    }

    [Fact]
    public void TryGetMinimum_IsTheLeastMember()
    {
        var set = new FenwickOrderStatisticSet(Universe);
        set.Insert(5);
        set.Insert(4);

        Assert.True(set.TryGetMinimum(out var least));
        Assert.Equal(4, least);
    }

    [Fact]
    public void TryGetMaximum_AnEmptySet_IsFalse() => Assert.False(new FenwickOrderStatisticSet(Universe).TryGetMaximum(out _));

    [Fact]
    public void Count_CountsTheMembers() => Assert.Equal(0, new FenwickOrderStatisticSet(Universe).Count);

    [Fact]
    public void FenwickOrderStatisticSet_AnEmptyUniverse_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new FenwickOrderStatisticSet(0));
}
