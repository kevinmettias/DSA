namespace DSAExperimentation.LeetCode.Harness.Tests.Probes;

// The benchmark tier's own workload limit for a comparison: flights of at most five stairs, narrower than
// the strategies' own reach, so a test can tell a comparison's limit from a strategy's.
internal static class ComparisonProbeReach
{
    private const int TallestFlight = 5;

    public static bool IsWithin(int stairs) => stairs <= TallestFlight;
}
