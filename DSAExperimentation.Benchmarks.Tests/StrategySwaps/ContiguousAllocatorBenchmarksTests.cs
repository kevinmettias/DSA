using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for ContiguousAllocatorBenchmarks: under each run-length mix first-fit both places and refuses
// requests, the cell scan answers what first-fit does, and both size indexes answer what best-fit over the run list does.
public sealed partial class ContiguousAllocatorBenchmarksTests
{
    private const int SmallCapacity = 1_024;

    public static TheoryData<RunLengthShape> Shapes { get; } = new() { RunLengthShape.SmallRuns, RunLengthShape.MixedRuns };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void FirstFit_PlacesSomeRequestsAndRefusesOthers(RunLengthShape shape)
    {
        var answers = BuildHarness(shape).FirstFit();

        Assert.Equal((true, true), (answers.Any(answer => answer > 0), answers.Any(answer => answer < 0)));
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void BestFit_PlacesSomeRequestsAndRefusesOthers(RunLengthShape shape)
    {
        var answers = BuildHarness(shape).BestFit();

        Assert.Equal((true, true), (answers.Any(answer => answer > 0), answers.Any(answer => answer < 0)));
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Setup_CalledAgain_RebuildsTheSameScript(RunLengthShape shape)
    {
        var harness = BuildHarness(shape);
        var first = harness.FirstFit();
        harness.Setup();

        Assert.Equal(first, harness.FirstFit());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void CellScan_AnswersTheFirstFit(RunLengthShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.FirstFit(), harness.CellScan());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void SizeIndexedInTreap_AnswersTheBestFit(RunLengthShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.BestFit(), harness.SizeIndexedInTreap());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void SizeIndexedInSortedArray_AnswersTheBestFit(RunLengthShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.BestFit(), harness.SizeIndexedInSortedArray());
    }

    private static ContiguousAllocatorBenchmarks BuildHarness(RunLengthShape shape)
    {
        var harness = new ContiguousAllocatorBenchmarks { Capacity = SmallCapacity, Shape = shape };
        harness.Setup();

        return harness;
    }
}
