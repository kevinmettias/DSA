using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The common-prefix workload: one pair per character, and the periodic text repeats its period.
public sealed partial class CommonPrefixWorkloadTests
{
    private const int Length = 21;

    private const string ThreePeriods = "abcdefgabcdefgabcdefg";

    [Fact]
    public void Build_OnePairPerCharacter() => Assert.Equal(Length, CommonPrefixWorkload.Build(TextShape.Random, Length).Pairs.Length);

    [Fact]
    public void Build_ThePeriodicText_RepeatsItsPeriod() => Assert.Equal(ThreePeriods, CommonPrefixWorkload.Build(TextShape.Periodic, Length).Text);
}
