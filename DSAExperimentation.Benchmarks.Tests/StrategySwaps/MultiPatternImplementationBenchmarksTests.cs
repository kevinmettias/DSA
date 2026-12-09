using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for MultiPatternImplementationBenchmarks: the patterns cut from the text are found, and every other
// implementation answers exactly what the automaton does.
public sealed partial class MultiPatternImplementationBenchmarksTests
{
    private const int FewPatterns = 10;

    public static TheoryData<int> PatternCounts { get; } = [10, 1_000];

    [Fact]
    public void Automaton_ThePatternsCutFromTheText_AreFound() => Assert.NotEmpty(BuildHarness(FewPatterns).Automaton());

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(FewPatterns);
        var first = harness.Automaton();
        harness.Setup();

        Assert.Equal(first, harness.Automaton());
    }

    [Theory]
    [MemberData(nameof(PatternCounts))]
    public void PerPatternPrefixFunction_AnswersTheAutomaton(int patternCount)
    {
        var harness = BuildHarness(patternCount);

        Assert.Equal(harness.Automaton(), harness.PerPatternPrefixFunction());
    }

    [Theory]
    [MemberData(nameof(PatternCounts))]
    public void PerPatternZFunction_AnswersTheAutomaton(int patternCount)
    {
        var harness = BuildHarness(patternCount);

        Assert.Equal(harness.Automaton(), harness.PerPatternZFunction());
    }

    [Theory]
    [MemberData(nameof(PatternCounts))]
    public void PerPatternRollingHash_AnswersTheAutomaton(int patternCount)
    {
        var harness = BuildHarness(patternCount);

        Assert.Equal(harness.Automaton(), harness.PerPatternRollingHash());
    }

    [Theory]
    [MemberData(nameof(PatternCounts))]
    public void LengthBuckets_AnswersTheAutomaton(int patternCount)
    {
        var harness = BuildHarness(patternCount);

        Assert.Equal(harness.Automaton(), harness.LengthBuckets());
    }

    [Theory]
    [MemberData(nameof(PatternCounts))]
    public void Naive_AnswersTheAutomaton(int patternCount)
    {
        var harness = BuildHarness(patternCount);

        Assert.Equal(harness.Automaton(), harness.Naive());
    }

    private static MultiPatternImplementationBenchmarks BuildHarness(int patternCount)
    {
        var harness = new MultiPatternImplementationBenchmarks { PatternCount = patternCount };
        harness.Setup();

        return harness;
    }
}
