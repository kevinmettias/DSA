using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using EntryStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<(int Position, int Key)>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The sliding-window experiment (program S; ARCHITECTURE 21.10): every implementation of IWindowAggregate under
// maximum read by WindowReadings.AggregatesOf over one seeded sequence - the monotonic deque (the baseline), two
// stacks under the maximum monoid, the heap with lazy deletion, and the scan, whose peek grows with the width - and
// the deque's compare-and-evict over bounded storage: the fixed array, and the circular buffer, the linked list and the
// deque composed from three array stacks behind a cap, each holding the width plus one. The capped circular buffer is
// the baseline's own storage behind the bounded contract, so it prices that boundary alone; the other three change the
// storage under the one technique, the last composing it across families - a deque built from stacks, whose peeks
// rebalance, under the technique that peeks both ends at every step.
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

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] MonotonicOverBoundedDeque() =>
        WindowReadings.AggregatesOf<BoundedMonotonicWindow<int, MaxWindowOrder<int>, BoundedDeque<(int Position, int Key)>>, int>(new(new(Width + 1)), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] MonotonicOverCappedCircular() =>
        WindowReadings.AggregatesOf<BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), Deque<(int Position, int Key)>>>, int>(
            new(new(Width + 1, new())), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] MonotonicOverCappedLinked() =>
        WindowReadings.AggregatesOf<BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), LinkedDeque<(int Position, int Key)>>>, int>(
            new(new(Width + 1, new())), _values, Width);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] MonotonicOverCappedStackTriple() =>
        WindowReadings.AggregatesOf<
            BoundedMonotonicWindow<int, MaxWindowOrder<int>, CappedDeque<(int Position, int Key), StackTripleDeque<(int Position, int Key), EntryStack>>>, int>(
            new(new(Width + 1, new(new(), new(), new()))), _values, Width);
}
