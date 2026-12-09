using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The frequency loop records how often each key was seen before it arrived.
public sealed partial class FrequencyRunTests
{
    private static readonly int[] Keys = [4, 4, 1, 4];
    private static readonly int[] SeenBefore = [0, 1, 0, 2];

    [Fact]
    public void Of_RepeatedKeys_CountsTheEarlierArrivals() => Assert.Equal(SeenBefore, FrequencyRun.Of(new AssociationList<int, int>(), Keys));
}
