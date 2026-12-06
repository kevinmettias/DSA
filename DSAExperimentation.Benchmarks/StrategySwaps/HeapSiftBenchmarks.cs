using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Sifting;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One push-then-pop workload run through the two sifts: Heap's hand-written SiftUp/SiftDown, and the
// general top-down walk in HeapByTopology, which reads its child table from W1a's heap-array witness.
// Both arms draw the same values and pop the same number, so their rolling checksums are equal by
// construction and the row is the general walk's cost over the array's arithmetic. The derived form
// rebuilds the witness's child table once per removal; the phase measurement records that, and the
// A/B decides nothing about which form exists.
public class HeapSiftBenchmarks
{
    private const int SequenceSeed = 20261205;
    private const int ValueBound = 1_000_000;
    private const int RollingHashMultiplier = 31;

    private int[] _values = null!;

    [Params(1_000, 10_000)]
    public int ElementCount { get; set; }

    [GlobalSetup]
    public void Setup() => _values = DrawValues(ElementCount);

    private static int[] DrawValues(int count)
    {
        var random = new Random(SequenceSeed);
        var values = new int[count];

        for (var position = 0; position < count; position++)
        {
            values[position] = random.Next(ValueBound);
        }

        return values;
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public long HandWritten()
        => Run(new HandWrittenHeap(new Heap<int, MinHeapOrder<int>>()));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long GeneralWalk()
        => Run(new GeneralWalkHeap(new HeapByTopology<int, MinHeapOrder<int>>()));

    // The workload is the fact both arms share: every value once, then half the elements removed. The
    // checksum is order-sensitive, so the arms agree only if they remove in the same order.
    private long Run<TOperations>(TOperations operations)
        where TOperations : struct, IHeapOperations
    {
        foreach (var value in _values)
        {
            operations.Push(value);
        }

        var checksum = 0L;

        for (var position = 0; position < _values.Length / 2; position++)
        {
            operations.TryPop(out var value);
            checksum = unchecked((checksum * RollingHashMultiplier) + value);
        }

        return checksum;
    }

    // The two heaps' public surfaces are the same but unrelated by type, so each arm names its own
    // operations as a struct over the class: the generic workload compiles one copy per arm and calls
    // each heap directly, with no boxing and no interface dispatch.
    private interface IHeapOperations
    {
        void Push(int value);

        bool TryPop(out int value);
    }

    private readonly struct HandWrittenHeap : IHeapOperations
    {
        private readonly Heap<int, MinHeapOrder<int>> _heap;

        public HandWrittenHeap(Heap<int, MinHeapOrder<int>> heap) => _heap = heap;

        void IHeapOperations.Push(int value) => _heap.Push(value);

        bool IHeapOperations.TryPop(out int value) => _heap.TryPop(out value);
    }

    private readonly struct GeneralWalkHeap : IHeapOperations
    {
        private readonly HeapByTopology<int, MinHeapOrder<int>> _heap;

        public GeneralWalkHeap(HeapByTopology<int, MinHeapOrder<int>> heap) => _heap = heap;

        void IHeapOperations.Push(int value) => _heap.Push(value);

        bool IHeapOperations.TryPop(out int value) => _heap.TryPop(out value);
    }
}
