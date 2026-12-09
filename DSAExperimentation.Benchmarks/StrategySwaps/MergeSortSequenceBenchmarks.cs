using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.DataStructures.Sequences;
using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The random-access sequence experiment (program S; ARCHITECTURE 21.10): merge sort over one seeded array, through its
// dedicated array overload (the baseline) and through its general overload over every implementation of
// IMutableRandomAccessSequence - the array, the dynamic array, the BCL list and the segments. Copying the values into
// each arm's storage is in every row, so the rows differ by how an element is reached and nothing else.
public class MergeSortSequenceBenchmarks
{
    private const int Seed = 912;

    private int[] _values = [];

    [Params(1_000, 100_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, Length).Select(_ => random.Next())];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int ArrayDirect()
    {
        int[] items = [.. _values];
        MergeSort.Sort(items);

        return items[^1];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int ArraySequence() => SortedLast(new ArrayIndexedSequence<int>([.. _values]));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int DynamicArraySequence() => SortedLast(new DynamicArrayIndexedSequence<int>(DynamicArrayOf(_values)));

    private static DynamicArray<int> DynamicArrayOf(int[] values)
    {
        var array = new DynamicArray<int>();

        foreach (var value in values)
        {
            array.Add(value);
        }

        return array;
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int ListSequence() => SortedLast(new ListIndexedSequence<int>([.. _values]));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int SegmentedSequence() => SortedLast(new SegmentedIndexedSequence<int>(_values));

    // The general overload over a sequence, answering its largest element once sorted.
    private static int SortedLast<TSequence>(TSequence sequence)
        where TSequence : struct, IMutableRandomAccessSequence<int>
    {
        MergeSort.Sort<int, TSequence>(sequence);

        return sequence.Get(sequence.Length - 1);
    }
}
