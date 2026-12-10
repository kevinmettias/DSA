using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for MultiPatternUseBenchmarks: built ahead, the automaton finds what the build-and-use class's does
// on the same workload, and every other matcher finds what it does.
public sealed partial class MultiPatternUseBenchmarksTests
{
    public static TheoryData<int> PatternCounts { get; } = [10, 1_000];

    [Theory]
    [MemberData(nameof(PatternCounts))]
    public void Automaton_AnswersTheBuildAndUseClass(int patternCount)
    {
        var buildAndUse = new MultiPatternImplementationBenchmarks { PatternCount = patternCount };
        buildAndUse.Setup();

        Assert.Equal(buildAndUse.Automaton(), BuildHarness(patternCount).Automaton());
    }

    [Theory]
    [MemberData(nameof(PatternCounts))]
    public void Setup_CalledAgain_AnswersTheSame(int patternCount)
    {
        var harness = BuildHarness(patternCount);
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

    private static MultiPatternUseBenchmarks BuildHarness(int patternCount)
    {
        var harness = new MultiPatternUseBenchmarks { PatternCount = patternCount };
        harness.Setup();

        return harness;
    }
}
