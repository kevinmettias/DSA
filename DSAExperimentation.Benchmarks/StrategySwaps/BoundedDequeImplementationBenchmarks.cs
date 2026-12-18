using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The bounded-deque experiment (program S; ARCHITECTURE 21.10): each window's maximum over one seeded sequence, through
// BoundedDequeReadings over every implementation of IBoundedDeque - the fixed array of the window's width (the
// baseline, BoundedDeque) and each deque with a cap: the circular buffer, the two stacks, the blocks, the linked list
// and the shifting list - at a narrow window and a wide one. Each row builds its deque inside the timed call.
// Its arms are generated from BoundedDequeConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the deque, the declared baseline marked so; this class keeps the workload and width.
[ArmConfigurations(typeof(BoundedDequeConfigurations))]
public partial class BoundedDequeImplementationBenchmarks
{
    private const int Seed = 239;
    private const int Length = 100_000;

    private int[] _values = [];

    [Params(8, 1_024)]
    public int Width { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _values = [.. Enumerable.Range(0, Length).Select(_ => random.Next())];
    }

    private int Capacity => Width;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TDeque>(TDeque configuration)
        where TDeque : IBoundedDeque<int> =>
        BoundedDequeReadings.WindowMaximaOf(configuration, _values, Width);
}
