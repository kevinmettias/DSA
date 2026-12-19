using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.SubstringIndexes;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The common-prefix queries alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// CommonPrefixImplementationBenchmarks' texts and pairs, each implementation built once in setup and only the queries
// timed, so a row reads what answering costs apart from what building cost - the suffix array under a segment tree
// (the baseline), under the bottom-up segment tree and under a sparse table, the rolling hash and the direct
// comparison. The build-and-use class less this one is the build's share.
// Its arms are generated from CommonPrefixConfigurations (phase 5): one per configuration declared benchmarked, each
// prepared once by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline marked so;
// this class keeps the workload.
[ArmConfigurations(typeof(CommonPrefixConfigurations))]
public partial class CommonPrefixUseBenchmarks
{
    private CommonPrefixWorkload _workload = null!;

    [Params(TextShape.Random, TextShape.Periodic)]
    public TextShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = CommonPrefixWorkload.Build(Shape, Length);
        PrepareDeclaredConfigurations();
    }

    private string Text => _workload.Text;

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TQueries>(TQueries configuration)
        where TQueries : ICommonPrefixQueries =>
        CommonPrefixRun.Of(configuration, _workload);
}
