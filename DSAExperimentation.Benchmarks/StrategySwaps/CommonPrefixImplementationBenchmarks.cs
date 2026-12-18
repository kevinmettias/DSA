using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.SubstringIndexes;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The common-prefix experiment (program S; ARCHITECTURE 21.10): every implementation of ICommonPrefixQueries built
// from one text and asked as many pairs as the text has characters, through one generic loop - the suffix array
// under a segment tree (the baseline), under the bottom-up segment tree and under a sparse table, the rolling hash
// searched by length, and the direct comparison. The bottom-up tree keeps the baseline's O(log n) query and drops its
// recursion, so it separates the sparse table's O(1) query from leaving the recursive tree (the review of 2026-12-09,
// its intermediate rungs). Preparation is in every row, so the suffix array's O(n log n) build stands against the direct
// comparison's none; the periodic text is where the direct comparison's long scans show.
// Its arms are generated from CommonPrefixConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the queries, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(CommonPrefixConfigurations))]
public partial class CommonPrefixImplementationBenchmarks
{
    private CommonPrefixWorkload _workload = null!;

    [Params(TextShape.Random, TextShape.Periodic)]
    public TextShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = CommonPrefixWorkload.Build(Shape, Length);

    private string Text => _workload.Text;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TQueries>(TQueries configuration)
        where TQueries : ICommonPrefixQueries =>
        CommonPrefixRun.Of(configuration, _workload);
}
