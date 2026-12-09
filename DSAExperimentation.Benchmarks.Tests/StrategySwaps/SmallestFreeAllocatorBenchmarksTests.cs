using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for SmallestFreeAllocatorBenchmarks: under each release pattern the dedicated allocator reserves every
// seat it is asked for, and every other arm reserves exactly what it does.
public sealed partial class SmallestFreeAllocatorBenchmarksTests
{
    private const int FewHeld = 32;

    public static TheoryData<AllocationShape> Shapes { get; } = new() { AllocationShape.SingleHole, AllocationShape.HalfReleased };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Dedicated_ReservesFirstEverySeatInOrder(AllocationShape shape)
    {
        var reserved = BuildHarness(shape).Dedicated();
        var everySeat = Enumerable.Range(0, FewHeld);

        Assert.Equal(everySeat, reserved.Take(FewHeld));
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Setup_CalledAgain_RebuildsTheSameScript(AllocationShape shape)
    {
        var harness = BuildHarness(shape);
        var first = harness.Dedicated();
        harness.Setup();

        Assert.Equal(first, harness.Dedicated());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Bounded_AnswersTheDedicated(AllocationShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Dedicated(), harness.Bounded());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void QueueInHeap_AnswersTheDedicated(AllocationShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Dedicated(), harness.QueueInHeap());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void QueueInIntHeap_AnswersTheDedicated(AllocationShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Dedicated(), harness.QueueInIntHeap());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void QueueInPairingHeap_AnswersTheDedicated(AllocationShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Dedicated(), harness.QueueInPairingHeap());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void OrderedInAvlTree_AnswersTheDedicated(AllocationShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Dedicated(), harness.OrderedInAvlTree());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void OrderedInSortedArray_AnswersTheDedicated(AllocationShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Dedicated(), harness.OrderedInSortedArray());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Scan_AnswersTheDedicated(AllocationShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Dedicated(), harness.Scan());
    }

    private static SmallestFreeAllocatorBenchmarks BuildHarness(AllocationShape shape)
    {
        var harness = new SmallestFreeAllocatorBenchmarks { Held = FewHeld, Shape = shape };
        harness.Setup();

        return harness;
    }
}
