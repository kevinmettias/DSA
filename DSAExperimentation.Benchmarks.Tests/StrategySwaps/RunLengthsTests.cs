using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The run-length mixes: small runs stay between one and eight identities, and the mixed shape also draws runs between 64
// and 256 - and nothing between the two bands.
public sealed partial class RunLengthsTests
{
    private const int Draws = 2_000;
    private const int SmallSeed = 3;
    private const int MixedSeed = 5;
    private const int LongestSmallRun = 8;
    private const int ShortestLargeRun = 64;

    [Fact]
    public void Next_SmallRuns_StaysBetweenOneAndEight()
    {
        var random = new Random(SmallSeed);
        var lengths = Enumerable.Range(0, Draws).Select(_ => RunLengths.Next(RunLengthShape.SmallRuns, random)).ToArray();

        Assert.Equal((1, LongestSmallRun), (lengths.Min(), lengths.Max()));
    }

    [Fact]
    public void Next_MixedRuns_SpansBothBands() => Assert.Equal((1, true), (MixedLengths().Min(), MixedLengths().Max() >= ShortestLargeRun));

    [Fact]
    public void Next_MixedRuns_DrawsNothingBetweenTheBands() =>
        Assert.DoesNotContain(MixedLengths(), length => length is > LongestSmallRun and < ShortestLargeRun);

    private static int[] MixedLengths()
    {
        var random = new Random(MixedSeed);

        return [.. Enumerable.Range(0, Draws).Select(_ => RunLengths.Next(RunLengthShape.MixedRuns, random))];
    }
}
