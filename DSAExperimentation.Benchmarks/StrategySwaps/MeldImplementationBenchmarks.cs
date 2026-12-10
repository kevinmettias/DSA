using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The meld experiment (program S; ARCHITECTURE 21.10): seeded runs merged through MeldReadings over every
// implementation of IMeldablePriorityQueue - the pairing heap (the baseline, whose meld links two roots), the leftist,
// skew and randomized heaps (which merge along a path), the binomial heap (binary addition), the array heap made
// meldable by moving the smaller queue's elements, the pairing heap made meldable the same way, and the scanned list.
// The two moving arms price the meld strategy and the heap apart (the review of 2026-12-09, its intermediate rungs):
// the pairing heap moving elements differs from the baseline by the strategy alone, and from the array heap moving
// elements by the heap alone. Each row creates its queues inside the timed
// call, so construction is in every row. Melded stops at the one queue the tournament leaves; Merged drains it too.
// The scanned list pops in O(n), which bounds the sizes.
public class MeldImplementationBenchmarks
{
    private const int Seed = 4127;
    private const int RunLength = 8;
    private const int ValueRange = 1_000_000;

    private IReadOnlyList<int>[] _runs = [];

    [Params(16, 512)]
    public int Runs { get; set; }

    [Params(MeldWork.Melded, MeldWork.Merged)]
    public MeldWork Work { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _runs = [.. Enumerable.Range(0, Runs).Select(_ => (IReadOnlyList<int>)[.. Enumerable.Range(0, RunLength).Select(_ => random.Next(ValueRange)).Order()])];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] Pairing() => Run<PairingHeap<int, MinHeapOrder<int>>>();

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Leftist() => Run<LeftistHeap<int, MinHeapOrder<int>>>();

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Skew() => Run<SkewHeap<int, MinHeapOrder<int>>>();

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Randomized() => Run<RandomizedMeldableHeap<int, MinHeapOrder<int>>>();

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Binomial() => Run<BinomialHeap<int, MinHeapOrder<int>>>();

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] ArrayHeapMovingElements() => Run<QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>>();

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] PairingHeapMovingElements() => Run<QueueAsMeldable<int, MinHeapOrder<int>, PairingHeap<int, MinHeapOrder<int>>>>();

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] ScannedList() => Run<ScanMeldQueue<int, MinHeapOrder<int>>>();

    // The tournament over one queue type: the melded queue's count and top, or every element in order.
    private int[] Run<TQueue>()
        where TQueue : IMeldablePriorityQueue<int, MinHeapOrder<int>, TQueue>, new()
    {
        if (Work == MeldWork.Merged)
        {
            return MeldReadings.MergedRuns<TQueue, int, MinHeapOrder<int>>(_runs);
        }

        var queue = MeldReadings.MeldedRuns<TQueue, int, MinHeapOrder<int>>(_runs);
        queue.TryPeek(out var top);

        return [queue.Count, top];
    }
}
