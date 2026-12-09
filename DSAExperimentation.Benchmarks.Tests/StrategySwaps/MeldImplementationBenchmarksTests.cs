using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for MeldImplementationBenchmarks: on each size and amount of work the pairing heap's answer is the
// workload's known shape - every element in ascending order, or the melded count of every element - and every other
// arm answers what the pairing heap does.
public sealed partial class MeldImplementationBenchmarksTests
{
    private const int RunLength = 8;

    public static TheoryData<int, MeldWork> Workloads { get; } = new()
    {
        { 16, MeldWork.Melded },
        { 16, MeldWork.Merged },
        { 512, MeldWork.Melded },
        { 512, MeldWork.Merged },
    };

    public static TheoryData<int> RunCounts { get; } = new() { 16, 512 };

    [Theory]
    [MemberData(nameof(RunCounts))]
    public void Pairing_Melded_CountsEveryElement(int runs) => Assert.Equal(runs * RunLength, BuildHarness(runs, MeldWork.Melded).Pairing()[0]);

    [Theory]
    [MemberData(nameof(RunCounts))]
    public void Pairing_Merged_ReleasesEveryElementInAscendingOrder(int runs)
    {
        var answer = BuildHarness(runs, MeldWork.Merged).Pairing();

        Assert.Equal([.. answer.Order()], answer);
        Assert.Equal(runs * RunLength, answer.Length);
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_RebuildsTheSameRuns(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);
        var first = harness.Pairing();
        harness.Setup();

        Assert.Equal(first, harness.Pairing());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Leftist_AnswersThePairingHeap(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);

        Assert.Equal(harness.Pairing(), harness.Leftist());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Skew_AnswersThePairingHeap(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);

        Assert.Equal(harness.Pairing(), harness.Skew());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Randomized_AnswersThePairingHeap(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);

        Assert.Equal(harness.Pairing(), harness.Randomized());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Binomial_AnswersThePairingHeap(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);

        Assert.Equal(harness.Pairing(), harness.Binomial());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ArrayHeapMovingElements_AnswersThePairingHeap(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);

        Assert.Equal(harness.Pairing(), harness.ArrayHeapMovingElements());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ScannedList_AnswersThePairingHeap(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);

        Assert.Equal(harness.Pairing(), harness.ScannedList());
    }

    private static MeldImplementationBenchmarks BuildHarness(int runs, MeldWork work)
    {
        var harness = new MeldImplementationBenchmarks { Runs = runs, Work = work };
        harness.Setup();

        return harness;
    }
}
