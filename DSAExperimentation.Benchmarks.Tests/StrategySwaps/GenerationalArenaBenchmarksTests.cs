using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for GenerationalArenaBenchmarks: at each population the baseline reads values, and every other arena
// reads exactly the same - handles name values, not the slots each arena chose.
public sealed partial class GenerationalArenaBenchmarksTests
{
    public static TheoryData<int> Populations { get; } = new() { 64, 16_384 };

    [Theory]
    [MemberData(nameof(Populations))]
    public void SmallestFreeSlots_ReadsValues(int population) => Assert.NotEqual(0L, BuildHarness(population).SmallestFreeSlots());

    [Theory]
    [MemberData(nameof(Populations))]
    public void Setup_CalledAgain_RebuildsTheSameScript(int population)
    {
        var harness = BuildHarness(population);
        var first = harness.SmallestFreeSlots();
        harness.Setup();

        Assert.Equal(first, harness.SmallestFreeSlots());
    }

    [Theory]
    [MemberData(nameof(Populations))]
    public void QueueSlots_AnswersTheBaseline(int population)
    {
        var harness = BuildHarness(population);

        Assert.Equal(harness.SmallestFreeSlots(), harness.QueueSlots());
    }

    [Theory]
    [MemberData(nameof(Populations))]
    public void ScannedSlots_AnswersTheBaseline(int population)
    {
        var harness = BuildHarness(population);

        Assert.Equal(harness.SmallestFreeSlots(), harness.ScannedSlots());
    }

    [Theory]
    [MemberData(nameof(Populations))]
    public void RetiringSmallestFreeSlots_AnswersTheBaseline(int population)
    {
        var harness = BuildHarness(population);

        Assert.Equal(harness.SmallestFreeSlots(), harness.RetiringSmallestFreeSlots());
    }

    [Theory]
    [MemberData(nameof(Populations))]
    public void FreeListSlots_AnswersTheFusedFreeList(int population)
    {
        var harness = BuildHarness(population);

        Assert.Equal(harness.FreeList(), harness.FreeListSlots());
    }

    [Theory]
    [MemberData(nameof(Populations))]
    public void Dense_AnswersTheBaseline(int population)
    {
        var harness = BuildHarness(population);

        Assert.Equal(harness.SmallestFreeSlots(), harness.Dense());
    }

    [Theory]
    [MemberData(nameof(Populations))]
    public void FreeList_AnswersTheBaseline(int population)
    {
        var harness = BuildHarness(population);

        Assert.Equal(harness.SmallestFreeSlots(), harness.FreeList());
    }

    private static GenerationalArenaBenchmarks BuildHarness(int population)
    {
        var harness = new GenerationalArenaBenchmarks { Population = population };
        harness.Setup();

        return harness;
    }
}
