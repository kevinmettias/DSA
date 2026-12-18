using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The deque experiment (program S; ARCHITECTURE 21.10): one seeded script over both ends run through every
// implementation of IDeque - the circular buffer (the baseline), the linked list, the two stacks, the blocks and the
// shifting list, whose front operations shift every item. Each arm starts empty, so growth is in every row. The two
// stacks run twice: as two lists split by index, and composed over three array stacks split by stack operations alone
// (R8), so the pair prices the composition.
// Its arms are generated from DequeConfigurations (phase 5): one per configuration declared benchmarked, each Arm
// over the deque, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(DequeConfigurations))]
public partial class DequeImplementationBenchmarks
{
    private DequeOperation[] _script = null!;

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = DequeEndsScript.Build(Steps);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<int> Arm<TDeque>(TDeque configuration)
        where TDeque : IDeque<int> =>
        DequeRun.Of(configuration, _script);
}
