using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for RateLimitPolicyBenchmarks: the bucket both admits and refuses requests at every limit and window,
// GCRA answers what the bucket does, and the sliding window answers the same stream differently - the policies' point.
public sealed partial class RateLimitPolicyBenchmarksTests
{
    public static TheoryData<int, int> Shapes { get; } = new() { { 16, 256 }, { 64, 256 }, { 16, 4_096 }, { 64, 4_096 } };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void TokenBucket_AdmitsAndRefuses(int limit, int window)
    {
        var admitted = BuildHarness(limit, window).TokenBucket();

        Assert.Equal((true, true), (admitted.Contains(true), admitted.Contains(false)));
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Setup_CalledAgain_RebuildsTheSameStream(int limit, int window)
    {
        var harness = BuildHarness(limit, window);
        var first = harness.TokenBucket();
        harness.Setup();

        Assert.Equal(first, harness.TokenBucket());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Gcra_AnswersTheTokenBucket(int limit, int window)
    {
        var harness = BuildHarness(limit, window);

        Assert.Equal(harness.TokenBucket(), harness.Gcra());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void SlidingWindow_AnswersTheStreamDifferently(int limit, int window)
    {
        var harness = BuildHarness(limit, window);

        Assert.NotEqual(harness.TokenBucket(), harness.SlidingWindow());
    }

    private static RateLimitPolicyBenchmarks BuildHarness(int limit, int window)
    {
        var harness = new RateLimitPolicyBenchmarks { Limit = limit, Window = window };
        harness.Setup();

        return harness;
    }
}
