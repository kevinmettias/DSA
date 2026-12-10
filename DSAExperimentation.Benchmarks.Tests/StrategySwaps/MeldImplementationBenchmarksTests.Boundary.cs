using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The meld strategy over the baseline's own heap (the review of 2026-12-09, its intermediate rungs): the pairing heap
// made meldable by moving elements answers what the pairing heap linking roots does, so the pair differs by the
// strategy alone.
public sealed partial class MeldImplementationBenchmarksTests
{
    [Theory]
    [MemberData(nameof(Workloads))]
    public void PairingHeapMovingElements_AnswersThePairingHeap(int runs, MeldWork work)
    {
        var harness = BuildHarness(runs, work);

        Assert.Equal(harness.Pairing(), harness.PairingHeapMovingElements());
    }
}
