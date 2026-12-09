using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The pattern-set workload: one pattern per count, the even-numbered ones cut from the text.
public sealed partial class PatternSetWorkloadTests
{
    private const int Count = 20;

    [Fact]
    public void Build_OnePatternPerCount() => Assert.Equal(Count, PatternSetWorkload.Build(Count).Patterns.Length);

    [Fact]
    public void Build_TheEvenPatternsOccurInTheText()
    {
        var workload = PatternSetWorkload.Build(Count);

        Assert.All(workload.Patterns.Where((_, index) => index % 2 == 0), pattern => Assert.Contains(pattern, workload.Text, StringComparison.Ordinal));
    }
}
