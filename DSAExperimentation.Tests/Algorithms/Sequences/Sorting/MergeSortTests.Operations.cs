using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Sorting;

// The merge sort's operation counts on its comparer (the review's complexity contracts): a sequence of
// length one compares nothing, a two-element merge compares once, and an eight-element merge stays
// inside n log2 n comparisons. A mutant that scans an already sorted run linearly fails the bound while
// the sorted answer still matches.
public sealed partial class MergeSortTests
{
    [Fact]
    public void Sort_EmptyAndSingleElement_MakeNoComparison()
    {
        var empty = new CountingOrder();
        var single = new CountingOrder();

        MergeSort.Sort(new int[0], empty);
        MergeSort.Sort([1], single);

        Assert.Equal((0, 0), (empty.Comparisons, single.Comparisons));
    }

    [Fact]
    public void Sort_TwoElements_ComparesOnce()
    {
        var order = new CountingOrder();

        MergeSort.Sort([2, 1], order);

        Assert.Equal(1, order.Comparisons);
    }

    [Fact]
    public void Sort_EightElements_ComparesAtMostEightLogTwoEightTimes()
    {
        var order = new CountingOrder();
        int[] values = [8, 3, 5, 1, 7, 2, 6, 4];

        MergeSort.Sort(values, order);

        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8], values);
        Assert.InRange(order.Comparisons, 1, 24);
    }

    private sealed class CountingOrder : IComparer<int>
    {
        public int Comparisons { get; private set; }

        public int Compare(int left, int right)
        {
            Comparisons++;
            return left.CompareTo(right);
        }
    }
}
