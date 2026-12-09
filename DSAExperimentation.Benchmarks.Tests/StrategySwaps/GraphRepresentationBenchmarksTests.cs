using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for GraphRepresentationBenchmarks: on each size the arrays per vertex reach almost every vertex of a
// random graph eight edges a vertex, and every other representation answers the same distances.
public sealed partial class GraphRepresentationBenchmarksTests
{
    // A random digraph of eight edges a vertex reaches nine in ten of its vertices from any one, with room to spare.
    private const int ReachedTenths = 9;
    private const int Tenths = 10;

    public static TheoryData<int> Sizes { get; } = new() { 1_000, 10_000 };

    [Theory]
    [MemberData(nameof(Sizes))]
    public void ArraysPerVertex_ReachesMostVertices(int vertices) =>
        Assert.True(BuildHarness(vertices).ArraysPerVertex().Count(distance => distance >= 0) > vertices * ReachedTenths / Tenths);

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Setup_CalledAgain_RebuildsTheSameGraph(int vertices)
    {
        var harness = BuildHarness(vertices);
        var first = harness.ArraysPerVertex();
        harness.Setup();

        Assert.Equal(first, harness.ArraysPerVertex());
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Nodes_AnswersTheArrays(int vertices)
    {
        var harness = BuildHarness(vertices);

        Assert.Equal(harness.ArraysPerVertex(), harness.Nodes());
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Compressed_AnswersTheArrays(int vertices)
    {
        var harness = BuildHarness(vertices);

        Assert.Equal(harness.ArraysPerVertex(), harness.Compressed());
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void SortedEdges_AnswersTheArrays(int vertices)
    {
        var harness = BuildHarness(vertices);

        Assert.Equal(harness.ArraysPerVertex(), harness.SortedEdges());
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void BitMatrix_AnswersTheArrays(int vertices)
    {
        var harness = BuildHarness(vertices);

        Assert.Equal(harness.ArraysPerVertex(), harness.BitMatrix());
    }

    private static GraphRepresentationBenchmarks BuildHarness(int vertices)
    {
        var harness = new GraphRepresentationBenchmarks { Vertices = vertices };
        harness.Setup();

        return harness;
    }
}
