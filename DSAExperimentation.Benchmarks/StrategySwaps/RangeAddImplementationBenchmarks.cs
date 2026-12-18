using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range-add experiment (program S; ARCHITECTURE 21.10): every implementation of IRangeAddRangeQuery run through
// one seeded script of a range addition then a range sum per position - the range Fenwick tree over its product
// group (the baseline), the lazy segment tree, the difference trees over the general and the dedicated point-add
// Fenwick tree, the dedicated sum range tree, and the plain array, whose O(length) operations stand against the
// trees' O(log n). Construction is in every row.
// Its arms are generated from RangeAddRangeQueryConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the range-add structure, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(RangeAddRangeQueryConfigurations))]
public partial class RangeAddImplementationBenchmarks
{
    private RangeAddWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RangeAddWorkload.Build(Length);

    private int Count => _workload.Length;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long[] Arm<TRanges>(TRanges configuration)
        where TRanges : IRangeAddRangeQuery<long> =>
        RangeAddRun.Of(configuration, _workload);
}
