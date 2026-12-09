using DSAExperimentation.Algorithms.Sequences.StringMatching;
using DSAExperimentation.DataStructures.Capabilities.PatternSets;
using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The multi-pattern experiment (program S; ARCHITECTURE 21.10): every implementation of IMultiPatternMatcher prepared
// from one seeded pattern set and run over one 100,000-letter text - the Aho-Corasick automaton (the baseline), one
// search per pattern under the prefix function, the Z-function and the rolling hash, the length buckets, and the
// naive comparison. Preparation is in every row, so the automaton's construction stands against the others' none.
public class MultiPatternImplementationBenchmarks
{
    private PatternSetWorkload _workload = null!;

    [Params(10, 1_000)]
    public int PatternCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = PatternSetWorkload.Build(PatternCount);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<PatternMatch> Automaton() => new AhoCorasick(_workload.Patterns).FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> PerPatternPrefixFunction() => new PerPatternMatcher<PrefixFunctionPatternSearch>(_workload.Patterns).FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> PerPatternZFunction() => new PerPatternMatcher<ZFunctionPatternSearch>(_workload.Patterns).FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> PerPatternRollingHash() => new PerPatternMatcher<RollingHashPatternSearch>(_workload.Patterns).FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> LengthBuckets() => new LengthBucketMatcher(_workload.Patterns).FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> Naive() => new NaivePatternMatcher(_workload.Patterns).FindAll(_workload.Text);
}
