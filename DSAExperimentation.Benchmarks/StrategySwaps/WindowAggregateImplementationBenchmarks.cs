using DSAExperimentation.Algorithms.Sequences.SlidingWindow;
using DSAExperimentation.DataStructures.Capabilities.Windows;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Windows;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The sliding-window experiment (program S; ARCHITECTURE 21.10): every implementation of IWindowAggregate under
// maximum read by WindowReadings.AggregatesOf over one seeded sequence - the monotonic deque (the baseline), two
// stacks under the maximum monoid, the heap with lazy deletion, and the scan, whose peek grows with the width - and
// the deque's compare-and-evict over bounded storage: the fixed array, and the circular buffer, the linked list and the
// deque composed from three array stacks behind a cap, each holding the width plus one. The capped circular buffer is
// the baseline's own storage behind the bounded contract, so it prices that boundary alone; the other three change the
// storage under the one technique, the last composing it across families - a deque built from stacks, whose peeks
// rebalance, under the technique that peeks both ends at every step.
// Its arms are generated from WindowAggregateConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the window aggregate, the declared baseline marked so; this class keeps the workload and the width.
[ArmConfigurations(typeof(WindowAggregateConfigurations))]
public partial class WindowAggregateImplementationBenchmarks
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

    private int ScriptCapacity => Width + 1;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TWindow>(TWindow configuration)
        where TWindow : IWindowAggregate<int> =>
        WindowReadings.AggregatesOf<TWindow, int>(configuration, _values, Width);
}
