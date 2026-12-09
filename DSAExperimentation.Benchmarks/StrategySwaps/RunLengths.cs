namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The run lengths each RunLengthShape draws (program S), for the contiguous allocation experiment's script.
/// <summary>Draws a request's run length under a run-length mix.</summary>
public static class RunLengths
{
    private const int SmallestRun = 1;
    private const int LongestSmallRun = 8;
    private const int SmallestLargeRun = 64;
    private const int LongestLargeRun = 256;
    private const int LargeOdds = 16;
    private const int LargeRoll = 0;

    /// <summary>The next run length the mix asks for.</summary>
    /// <param name="shape">The run-length mix.</param>
    /// <param name="random">The seeded source the script draws from.</param>
    /// <returns>A small run, or under the mixed shape one time in sixteen a large one.</returns>
    public static int Next(RunLengthShape shape, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (shape == RunLengthShape.MixedRuns && random.Next(LargeOdds) == LargeRoll)
        {
            return random.Next(SmallestLargeRun, LongestLargeRun + 1);
        }

        return random.Next(SmallestRun, LongestSmallRun + 1);
    }
}
