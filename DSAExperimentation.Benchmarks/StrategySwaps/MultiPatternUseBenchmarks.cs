using DSAExperimentation.Algorithms.Sequences.StringMatching;
using DSAExperimentation.DataStructures.Capabilities.PatternSets;
using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The multi-pattern search alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// MultiPatternImplementationBenchmarks' patterns and text, each matcher built once in setup and only FindAll timed, so a
// row reads what searching costs apart from what building the matcher cost - the automaton (the baseline), each
// single-pattern search run per pattern, the length buckets and the naive comparison. The build-and-use class less
// this one is the build's share, the share the record's "at ten patterns comparing every one beats building the
// automaton" turns on.
public class MultiPatternUseBenchmarks
{
    private PatternSetWorkload _workload = null!;
    private AhoCorasick _automaton = null!;
    private PerPatternMatcher<PrefixFunctionPatternSearch> _perPatternPrefixFunction = null!;
    private PerPatternMatcher<ZFunctionPatternSearch> _perPatternZFunction = null!;
    private PerPatternMatcher<RollingHashPatternSearch> _perPatternRollingHash = null!;
    private LengthBucketMatcher _lengthBuckets = null!;
    private NaivePatternMatcher _naive = null!;

    [Params(10, 1_000)]
    public int PatternCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = PatternSetWorkload.Build(PatternCount);
        var patterns = _workload.Patterns;
        _automaton = new(patterns);
        _perPatternPrefixFunction = new(patterns);
        _perPatternZFunction = new(patterns);
        _perPatternRollingHash = new(patterns);
        _lengthBuckets = new(patterns);
        _naive = new(patterns);
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public List<PatternMatch> Automaton() => _automaton.FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> PerPatternPrefixFunction() => _perPatternPrefixFunction.FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> PerPatternZFunction() => _perPatternZFunction.FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> PerPatternRollingHash() => _perPatternRollingHash.FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> LengthBuckets() => _lengthBuckets.FindAll(_workload.Text);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public List<PatternMatch> Naive() => _naive.FindAll(_workload.Text);
}
