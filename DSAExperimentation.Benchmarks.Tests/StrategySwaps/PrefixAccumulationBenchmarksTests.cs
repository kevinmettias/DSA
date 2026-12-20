using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for PrefixAccumulationBenchmarks: every stored-partial arm answers the scan baseline over the
// same seeded fixed sequence and ranges.
public sealed partial class PrefixAccumulationBenchmarksTests
{
    [Theory]
    [InlineData(1_000)]
    [InlineData(16_000)]
    public void PrefixSums_AnswersTheScan(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Scan(), harness.PrefixSums());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(16_000)]
    public void Fenwick_AnswersTheScan(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Scan(), harness.Fenwick());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(16_000)]
    public void SumFenwick_AnswersTheScan(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Scan(), harness.SumFenwick());
    }

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(1_000);
        var first = harness.PrefixSums();
        harness.Setup();

        Assert.Equal(first, harness.PrefixSums());
    }

    private static PrefixAccumulationBenchmarks BuildHarness(int length)
    {
        var harness = new PrefixAccumulationBenchmarks { Length = length };
        harness.Setup();

        return harness;
    }
}
