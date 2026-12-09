using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for DecreaseKeyFrontierBenchmarks: the source reaches others, and every other frontier gives
// exactly the distances the binary indexed heap does.
public sealed partial class DecreaseKeyFrontierBenchmarksTests
{
    private const int Sparse = 4;

    public static TheoryData<int> Densities { get; } = [4, 256];

    [Fact]
    public void BinaryIndexedHeap_TheSourceReachesOthers() => Assert.True(BuildHarness(Sparse).BinaryIndexedHeap() > 0);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameGraph()
    {
        var harness = BuildHarness(Sparse);
        var first = harness.BinaryIndexedHeap();
        harness.Setup();

        Assert.Equal(first, harness.BinaryIndexedHeap());
    }

    [Theory]
    [MemberData(nameof(Densities))]
    public void TreeHeapBinary_AnswersTheIndexedHeap(int edgesPerVertex)
    {
        var harness = BuildHarness(edgesPerVertex);

        Assert.Equal(harness.BinaryIndexedHeap(), harness.TreeHeapBinary());
    }

    [Theory]
    [MemberData(nameof(Densities))]
    public void TreeHeapFourAry_AnswersTheIndexedHeap(int edgesPerVertex)
    {
        var harness = BuildHarness(edgesPerVertex);

        Assert.Equal(harness.BinaryIndexedHeap(), harness.TreeHeapFourAry());
    }

    [Theory]
    [MemberData(nameof(Densities))]
    public void TreeHeapSixteenAry_AnswersTheIndexedHeap(int edgesPerVertex)
    {
        var harness = BuildHarness(edgesPerVertex);

        Assert.Equal(harness.BinaryIndexedHeap(), harness.TreeHeapSixteenAry());
    }

    [Theory]
    [MemberData(nameof(Densities))]
    public void Scan_AnswersTheIndexedHeap(int edgesPerVertex)
    {
        var harness = BuildHarness(edgesPerVertex);

        Assert.Equal(harness.BinaryIndexedHeap(), harness.Scan());
    }

    private static DecreaseKeyFrontierBenchmarks BuildHarness(int edgesPerVertex)
    {
        var harness = new DecreaseKeyFrontierBenchmarks { EdgesPerVertex = edgesPerVertex };
        harness.Setup();

        return harness;
    }
}
