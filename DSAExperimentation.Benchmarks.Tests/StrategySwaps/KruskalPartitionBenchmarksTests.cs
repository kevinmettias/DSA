using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for KruskalPartitionBenchmarks: the standard partition spans every vertex Kruskal reaches with
// at most one edge fewer than the vertex count, and every other partition accepts exactly its edges.
public sealed partial class KruskalPartitionBenchmarksTests
{
    public static TheoryData<int> VertexCounts { get; } = new() { 500, 2_000 };

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void StandardDisjointSet_AcceptsFewerEdgesThanVertices(int vertexCount) =>
        Assert.True(BuildHarness(vertexCount).StandardDisjointSet().Count < vertexCount);

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Setup_CalledAgain_RebuildsTheSameGraph(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);
        var first = harness.StandardDisjointSet();
        harness.Setup();

        Assert.Equal(first, harness.StandardDisjointSet());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void ForestBySizeHalved_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.ForestBySizeHalved());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void ForestNaiveUncompressed_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.ForestNaiveUncompressed());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void SignedSizes_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.SignedSizes());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void QuickFindLabels_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.QuickFindLabels());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Reachability_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.Reachability());
    }

    private static KruskalPartitionBenchmarks BuildHarness(int vertexCount)
    {
        var harness = new KruskalPartitionBenchmarks { VertexCount = vertexCount };
        harness.Setup();

        return harness;
    }
}
