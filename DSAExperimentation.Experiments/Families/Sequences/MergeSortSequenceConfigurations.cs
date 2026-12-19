using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The merge-sort sequence experiment (program S; phase 5): merge sort over one seeded array, through its dedicated
// array overload (the baseline) and through its general overload over the array, dynamic array, BCL list and
// segment implementations of IMutableRandomAccessSequence. Copying the values into each arm's storage is in every
// arm. The experiment has no generic contract suite of its own; its harness tests hold the arms to one another, so
// its configurations are admitted to the benchmark alone.
/// <summary>The merge-sort sequence family's configurations and their sort strategies.</summary>
[Family(typeof(MergeSortSequenceConfigurations.IMergeSortSequenceStrategy<>), Benchmark = "MergeSortSequenceBenchmarks")]
public static class MergeSortSequenceConfigurations
{
    private const string NoLawSuite = "the merge-sort sequence experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A merge-sort sequence strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IMergeSortSequenceStrategy<TSelf>
        where TSelf : struct, IMergeSortSequenceStrategy<TSelf>
    {
        /// <summary>Copies the values into this strategy's storage, sorts them and returns the largest.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="values">The values to sort.</param>
        /// <returns>The largest value after sorting.</returns>
        static abstract int SortAndLast(TSelf strategy, int[] values);
    }

    /// <summary>The dedicated array overload, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ArrayDirect", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static ArrayDirectStrategy ArrayDirect() => default;

    /// <summary>The general overload over the array sequence.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ArraySequence", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ArraySequenceStrategy ArraySequence() => default;

    /// <summary>The general overload over the dynamic array sequence.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("DynamicArraySequence", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DynamicArraySequenceStrategy DynamicArraySequence() => default;

    /// <summary>The general overload over the BCL list sequence.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ListSequence", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ListSequenceStrategy ListSequence() => default;

    /// <summary>The general overload over the segmented sequence.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("SegmentedSequence", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static SegmentedSequenceStrategy SegmentedSequence() => default;

    /// <summary>The dedicated array overload strategy.</summary>
    public readonly struct ArrayDirectStrategy : IMergeSortSequenceStrategy<ArrayDirectStrategy>
    {
        /// <inheritdoc/>
        public static int SortAndLast(ArrayDirectStrategy strategy, int[] values)
        {
            int[] items = [.. values];
            MergeSort.Sort(items);

            return items[^1];
        }
    }

    /// <summary>The array sequence strategy.</summary>
    public readonly struct ArraySequenceStrategy : IMergeSortSequenceStrategy<ArraySequenceStrategy>
    {
        /// <inheritdoc/>
        public static int SortAndLast(ArraySequenceStrategy strategy, int[] values) =>
            SortedLast(new ArrayIndexedSequence<int>([.. values]));
    }

    /// <summary>The dynamic array sequence strategy.</summary>
    public readonly struct DynamicArraySequenceStrategy : IMergeSortSequenceStrategy<DynamicArraySequenceStrategy>
    {
        /// <inheritdoc/>
        public static int SortAndLast(DynamicArraySequenceStrategy strategy, int[] values) =>
            SortedLast(new DynamicArrayIndexedSequence<int>(DynamicArrayOf(values)));
    }

    /// <summary>The list sequence strategy.</summary>
    public readonly struct ListSequenceStrategy : IMergeSortSequenceStrategy<ListSequenceStrategy>
    {
        /// <inheritdoc/>
        public static int SortAndLast(ListSequenceStrategy strategy, int[] values) =>
            SortedLast(new ListIndexedSequence<int>([.. values]));
    }

    /// <summary>The segmented sequence strategy.</summary>
    public readonly struct SegmentedSequenceStrategy : IMergeSortSequenceStrategy<SegmentedSequenceStrategy>
    {
        /// <inheritdoc/>
        public static int SortAndLast(SegmentedSequenceStrategy strategy, int[] values) =>
            SortedLast(new SegmentedIndexedSequence<int>(values));
    }

    private static DynamicArray<int> DynamicArrayOf(int[] values)
    {
        var array = new DynamicArray<int>();

        foreach (var value in values)
        {
            array.Add(value);
        }

        return array;
    }

    // The general overload over a sequence, answering its largest element once sorted.
    private static int SortedLast<TSequence>(TSequence sequence)
        where TSequence : struct, IMutableRandomAccessSequence<int>
    {
        MergeSort.Sort<int, TSequence>(sequence);

        return sequence.Get(sequence.Length - 1);
    }
}
