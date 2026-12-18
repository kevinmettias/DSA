using DSAExperimentation.DataStructures.Sequences.Cursors;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The cursor experiment (program S; ARCHITECTURE 21.10): one seeded editing session run through every implementation
// of ICursorSequence - the two stacks (the baseline), the indexed store, whose every edit shifts what follows, and the
// gap buffer. Each arm starts empty, so growth is in every row.
// Its arms are generated from CursorSequenceConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the cursor sequence, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(CursorSequenceConfigurations))]
public partial class CursorSequenceImplementationBenchmarks
{
    private (EditOperation Operation, int Reach)[] _script = [];

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = EditScript.Build(Steps);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long Arm<TSequence>(TSequence configuration)
        where TSequence : ICursorSequence<int> =>
        EditRun.Of(configuration, _script);
}
