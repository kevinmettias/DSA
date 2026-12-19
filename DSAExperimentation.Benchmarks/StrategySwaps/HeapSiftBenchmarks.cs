using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PriorityQueues;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One push-then-pop workload run through Heap's hand-written SiftUp/SiftDown, the general top-down
// walk in HeapByTopology (which reads its child table from W1a's heap-array witness), and ComposedHeap
// over the same binary shape, growable buffer and minimum order with SwapSift, HoleSift, BottomUpSift
// and WalkSift. The four composed arms hold shape, storage and order equal, so SwapSift against
// WalkSift is the like-for-like maintenance comparison S9 named; the HandWritten/GeneralWalk pair
// remains the Heap/HeapByTopology comparison whose witness rebuild is recorded. Every arm draws
// the same values and pops the same number, so their rolling checksums are equal by construction.
// Its arms are generated from HeapSiftConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the sift strategy, the declared baseline marked so; this class keeps the drawn values.
[ArmConfigurations(typeof(HeapSiftConfigurations))]
public partial class HeapSiftBenchmarks
{
    private const int SequenceSeed = 20261205;
    private const int ValueBound = 1_000_000;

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

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, HeapSiftConfigurations.IHeapSiftStrategy<TStrategy> =>
        TStrategy.Checksum(configuration, _values);
}
