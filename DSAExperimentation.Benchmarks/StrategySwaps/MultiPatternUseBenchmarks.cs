using DSAExperimentation.DataStructures.Capabilities.PatternSets;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PatternSets;
using PatternMatch = DSAExperimentation.DataStructures.Capabilities.PatternSets.PatternMatch;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The multi-pattern search alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// MultiPatternImplementationBenchmarks' patterns and text, each matcher built once in setup and only FindAll timed, so a
// row reads what searching costs apart from what building the matcher cost - the automaton (the baseline), each
// single-pattern search run per pattern, the length buckets and the naive comparison. The build-and-use class less
// this one is the build's share, the share the record's "at ten patterns comparing every one beats building the
// automaton" turns on.
// Its arms are generated from MultiPatternMatcherConfigurations (phase 5): one per configuration declared benchmarked,
// each prepared once by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline marked
// so; this class keeps the workload.
[ArmConfigurations(typeof(MultiPatternMatcherConfigurations))]
public partial class MultiPatternUseBenchmarks
{
    private PatternSetWorkload _workload = null!;

    [Params(10, 1_000)]
    public int PatternCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = PatternSetWorkload.Build(PatternCount);
        PrepareDeclaredConfigurations();
    }

    private IEnumerable<string> Patterns => _workload.Patterns;

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<PatternMatch> Arm<TMatcher>(TMatcher configuration)
        where TMatcher : IMultiPatternMatcher =>
        configuration.FindAll(_workload.Text);
}
