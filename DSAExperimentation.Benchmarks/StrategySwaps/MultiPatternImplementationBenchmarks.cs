using DSAExperimentation.DataStructures.Capabilities.PatternSets;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PatternSets;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The multi-pattern experiment (program S; ARCHITECTURE 21.10): every implementation of IMultiPatternMatcher prepared
// from one seeded pattern set and run over one 100,000-letter text - the Aho-Corasick automaton (the baseline), one
// search per pattern under the prefix function, the Z-function and the rolling hash, the length buckets, and the
// naive comparison. Preparation is in every row, so the automaton's construction stands against the others' none.
// Its arms are generated from MultiPatternMatcherConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the matcher, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(MultiPatternMatcherConfigurations))]
public partial class MultiPatternImplementationBenchmarks
{
    private PatternSetWorkload _workload = null!;

    [Params(10, 1_000)]
    public int PatternCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = PatternSetWorkload.Build(PatternCount);

    private IEnumerable<string> Patterns => _workload.Patterns;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<PatternMatch> Arm<TMatcher>(TMatcher configuration)
        where TMatcher : IMultiPatternMatcher =>
        configuration.FindAll(_workload.Text);
}
