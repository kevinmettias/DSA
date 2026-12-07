using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Algorithms.Sequences.Sorting;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Sorting;

public sealed partial class MergeSortTests
{
    [Fact]
    public void Sort_UnsortedSequence_SortsAscending()
    {
        var sequence = new ArrayIndexedSequence<int>([5, 3, 8, 1, 9, 2, 7]);

        MergeSort.Sort<int, ArrayIndexedSequence<int>>(sequence);

        Assert.Equal([1, 2, 3, 5, 7, 8, 9], ToArray(sequence));
    }

    [Fact]
    public void Sort_AlreadySortedSequence_RemainsSorted()
    {
        var sequence = new ArrayIndexedSequence<int>([1, 2, 3, 4, 5]);

        MergeSort.Sort<int, ArrayIndexedSequence<int>>(sequence);

        Assert.Equal([1, 2, 3, 4, 5], ToArray(sequence));
    }

    [Fact]
    public void Sort_EmptySequence_DoesNotThrow()
    {
        var sequence = new ArrayIndexedSequence<int>([]);

        MergeSort.Sort<int, ArrayIndexedSequence<int>>(sequence);

        Assert.Empty(ToArray(sequence));
    }

    [Fact]
    public void Sort_SingleElementSequence_RemainsUnchanged()
    {
        var sequence = new ArrayIndexedSequence<int>([5]);

        MergeSort.Sort<int, ArrayIndexedSequence<int>>(sequence);

        Assert.Equal([5], ToArray(sequence));
    }

    [Fact]
    public void Sort_WithDuplicates_SortsAllOccurrences()
    {
        var sequence = new ArrayIndexedSequence<int>([3, 1, 3, 1, 3]);

        MergeSort.Sort<int, ArrayIndexedSequence<int>>(sequence);

        Assert.Equal([1, 1, 3, 3, 3], ToArray(sequence));
    }

    [Fact]
    public void Sort_WithCustomComparer_SortsDescending()
    {
        var sequence = new ArrayIndexedSequence<int>([5, 3, 8, 1, 9]);
        var descendingComparer = Comparer<int>.Create((left, right) => right.CompareTo(left));

        MergeSort.Sort<int, ArrayIndexedSequence<int>>(sequence, descendingComparer);

        Assert.Equal([9, 8, 5, 3, 1], ToArray(sequence));
    }

    [Fact]
    public void Sort_OverDynamicArrayIndexedSequence_ProducesSameResultAsArrayIndexedSequence()
    {
        int[] values = [5, 3, 8, 1, 9, 2, 7];
        var arraySequence = new ArrayIndexedSequence<int>((int[])values.Clone());

        var dynamicArray = new DynamicArray<int>();
        foreach (var value in values)
        {
            dynamicArray.Add(value);
        }

        var dynamicArraySequence = new DynamicArrayIndexedSequence<int>(dynamicArray);

        MergeSort.Sort<int, ArrayIndexedSequence<int>>(arraySequence);
        MergeSort.Sort<int, DynamicArrayIndexedSequence<int>>(dynamicArraySequence);

        Assert.Equal(ToArray(arraySequence), ToArray(dynamicArraySequence));
    }

    [Fact]
    public void Sort_Array_SortsTheArrayInPlace()
    {
        int[] values = [5, 3, 8, 1, 9, 2, 7];

        MergeSort.Sort(values);

        Assert.Equal([1, 2, 3, 5, 7, 8, 9], values);
    }

    [Fact]
    public void Sort_ArrayWithComparer_SortsByTheComparer()
    {
        string[] words = ["pear", "Apple", "fig", "apple"];

        MergeSort.Sort(words, StringComparer.Ordinal);

        Assert.Equal(["Apple", "apple", "fig", "pear"], words);
    }

    [Fact]
    public void Sort_ArrayWithComparer_KeepsEqualKeysInTheirOriginalOrder()
    {
        (int Key, char Label)[] pairs = [(2, 'a'), (1, 'b'), (2, 'c'), (1, 'd')];
        var byKey = Comparer<(int Key, char Label)>.Create((left, right) => left.Key.CompareTo(right.Key));

        MergeSort.Sort(pairs, byKey);

        Assert.Equal([(1, 'b'), (1, 'd'), (2, 'a'), (2, 'c')], pairs);
    }

    [Fact]
    public void SortedCopy_Array_ReturnsTheItemsSortedAndLeavesTheArrayAsItWas()
    {
        int[] values = [5, 3, 8, 1, 9, 2, 7];

        var sorted = MergeSort.SortedCopy(values);

        Assert.Equal([1, 2, 3, 5, 7, 8, 9], sorted);
        Assert.Equal([5, 3, 8, 1, 9, 2, 7], values);
    }

    [Fact]
    public void SortedCopy_Slice_SortsOnlyTheSlice()
    {
        int[] values = [9, 4, 2, 7, 0];

        var sorted = MergeSort.SortedCopy(values.AsSpan(1, 3));

        Assert.Equal([2, 4, 7], sorted);
    }

    [Fact]
    public void SortedCopy_Empty_ReturnsAnEmptyArray()
    {
        var sorted = MergeSort.SortedCopy(ReadOnlySpan<int>.Empty);

        Assert.Empty(sorted);
    }

    [Fact]
    public void SortedCopy_ArrayWithComparer_KeepsEqualKeysInTheirOriginalOrderAndLeavesTheArrayAsItWas()
    {
        (int Key, char Label)[] pairs = [(2, 'a'), (1, 'b'), (2, 'c'), (1, 'd')];
        var byKey = Comparer<(int Key, char Label)>.Create((left, right) => left.Key.CompareTo(right.Key));

        var sorted = MergeSort.SortedCopy(pairs, byKey);

        Assert.Equal([(1, 'b'), (1, 'd'), (2, 'a'), (2, 'c')], sorted);
        Assert.Equal([(2, 'a'), (1, 'b'), (2, 'c'), (1, 'd')], pairs);
    }

    private static int[] ToArray<TSequence>(TSequence sequence)
        where TSequence : struct, IMutableRandomAccessSequence<int>
    {
        var result = new int[sequence.Length];

        for (var i = 0; i < sequence.Length; i++)
        {
            result[i] = sequence.Get(i);
        }

        return result;
    }
}
