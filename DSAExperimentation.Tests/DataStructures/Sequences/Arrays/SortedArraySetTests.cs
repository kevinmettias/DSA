using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Arrays;

// The sorted array's own edges: a repeat insertion changes nothing, an insertion between members lands in order, a
// deletion of an absent value changes nothing, and the extremes are the array's ends. The contract suite holds the rest.
public sealed partial class SortedArraySetTests
{
    [Fact]
    public void Insert_ARepeatedValue_LeavesTheSetUnchanged()
    {
        var set = Filled(5, 3);

        set.Insert(5);

        Assert.Equal(2, set.Count);
    }

    [Fact]
    public void TryGetMinimum_AfterInsertionsOutOfOrder_IsTheLeast() => Assert.Equal((true, 1), (Filled(4, 1, 9).TryGetMinimum(out var least), least));

    [Fact]
    public void TryGetMaximum_AfterInsertionsOutOfOrder_IsTheGreatest() => Assert.Equal((true, 9), (Filled(4, 1, 9).TryGetMaximum(out var greatest), greatest));

    [Fact]
    public void TryDelete_AnAbsentValue_IsFalseAndChangesNothing()
    {
        var set = Filled(2, 6);

        Assert.Equal((false, 2), (set.TryDelete(4), set.Count));
    }

    [Fact]
    public void Has_ADeletedValue_IsFalse()
    {
        var set = Filled(2, 6, 8);

        set.TryDelete(6);

        Assert.False(set.Has(6));
    }

    [Fact]
    public void Count_OfAnEmptySet_IsZero() => Assert.Equal(0, new SortedArraySet<int>().Count);

    private static SortedArraySet<int> Filled(params int[] values)
    {
        var set = new SortedArraySet<int>();

        foreach (var value in values)
        {
            set.Insert(value);
        }

        return set;
    }
}
