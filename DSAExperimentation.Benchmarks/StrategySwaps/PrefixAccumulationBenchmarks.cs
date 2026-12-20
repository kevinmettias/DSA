using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The prefix-accumulation range-query experiment (ARCHITECTURE 21.10): every configuration of
// PrefixAccumulationConfigurations over one seeded fixed sequence and the same seeded ranges.
// Its arms are generated from PrefixAccumulationConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the range query, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(PrefixAccumulationConfigurations))]
public partial class PrefixAccumulationBenchmarks
{
    private PrefixAccumulationWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = PrefixAccumulationWorkload.Build(Length);

    private int[] Values => _workload.Values;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TQuery>(TQuery configuration)
        where TQuery : IRangeQuery<int> =>
        PrefixAccumulationRun.Of(configuration, _workload);
}
