using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for ParetoFrontierImplementationBenchmarks: on each shape and size the scanned list's skyline never
// exceeds the points offered, the anti-correlated skyline ends larger than the independent one, and the staircase
// answers what the scanned list does.
public sealed partial class ParetoFrontierImplementationBenchmarksTests
{
    public static TheoryData<SkylineShape, int> Workloads { get; } = new()
    {
        { SkylineShape.Independent, 1_000 },
        { SkylineShape.Independent, 10_000 },
        { SkylineShape.AntiCorrelated, 1_000 },
        { SkylineShape.AntiCorrelated, 10_000 },
    };

    public static TheoryData<int> Sizes { get; } = new() { 1_000, 10_000 };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ScannedList_EverySize_IsWithinThePointsOffered(SkylineShape shape, int points) =>
        Assert.All(BuildHarness(shape, points).ScannedList(), size => Assert.InRange(size, 1, points));

    [Theory]
    [MemberData(nameof(Sizes))]
    public void ScannedList_AntiCorrelatedPoints_EndWithTheLargerSkyline(int points) =>
        Assert.True(BuildHarness(SkylineShape.AntiCorrelated, points).ScannedList()[^1] > BuildHarness(SkylineShape.Independent, points).ScannedList()[^1]);

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_RebuildsTheSamePoints(SkylineShape shape, int points)
    {
        var harness = BuildHarness(shape, points);
        var first = harness.ScannedList();
        harness.Setup();

        Assert.Equal(first, harness.ScannedList());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Staircase_AnswersTheScannedList(SkylineShape shape, int points)
    {
        var harness = BuildHarness(shape, points);

        Assert.Equal(harness.ScannedList(), harness.Staircase());
    }

    private static ParetoFrontierImplementationBenchmarks BuildHarness(SkylineShape shape, int points)
    {
        var harness = new ParetoFrontierImplementationBenchmarks { Shape = shape, Points = points };
        harness.Setup();

        return harness;
    }
}
