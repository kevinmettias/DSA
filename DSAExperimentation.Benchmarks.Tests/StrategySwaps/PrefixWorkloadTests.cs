using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The prefix workload: as many probes as words, and the same from build to build.
public sealed partial class PrefixWorkloadTests
{
    private const int Count = 40;

    [Fact]
    public void Build_AsManyProbesAsWords() => Assert.Equal(Count, PrefixWorkload.Build(Count).Probes.Length);

    [Fact]
    public void Build_IsTheSameFromBuildToBuild() => Assert.Equal(PrefixWorkload.Build(Count).Words, PrefixWorkload.Build(Count).Words);
}
