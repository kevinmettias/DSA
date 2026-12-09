using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The sliding-window experiment (program S; ARCHITECTURE 21.10): every implementation of IWindowAggregate under
// maximum read by WindowReadings.AggregatesOf over one seeded sequence - the monotonic deque (the baseline), two
// stacks under the maximum monoid, the heap with lazy deletion, and the scan, whose peek grows with the width.
public class WindowAggregateImplementationBenchmarks
{
    private const int Seed = 239;
    private const int Length = 100_000;

    private int[] _values = null!;

    [Params(8, 1_024)]
    public int Width { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, Length).Select(_ => random.Next())];
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] Monotonic() => WindowReadings.AggregatesOf<MonotonicDeque<int, MaxWindowOrder<int>>, int>(new(), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] TwoStacks() => WindowReadings.AggregatesOf<TwoStackWindow<int, Maximum<int>>, int>(new(), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] HeapLazy() => WindowReadings.AggregatesOf<HeapWindow<int, MaxHeapOrder<int>>, int>(new(), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Scanned() => WindowReadings.AggregatesOf<ScanWindow<int, Maximum<int>>, int>(new(), _values, Width);
}
