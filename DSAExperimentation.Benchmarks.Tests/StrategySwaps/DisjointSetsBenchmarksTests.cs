using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for DisjointSetsBenchmarks: on each script and size the setup's workload gives the direct
// baseline the script's known answers - under the chain every query from element 0 is connected - and every arm
// answers what the baseline does.
public sealed partial class DisjointSetsBenchmarksTests
{
    public static TheoryData<UnionScript, int> Workloads { get; } = new()
    {
        { UnionScript.RandomPairs, 1_000 },
        { UnionScript.RandomPairs, 4_000 },
        { UnionScript.Chain, 1_000 },
        { UnionScript.Chain, 4_000 },
    };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void DirectOverDisjointSet_UnderTheChain_ConnectsEveryQuery(UnionScript script, int count)
    {
        var answers = BuildHarness(script, count).DirectOverDisjointSet();

        Assert.Equal(script == UnionScript.Chain, answers.All(answer => answer));
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_RebuildsTheSameScript(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);
        var first = harness.DirectOverDisjointSet();
        harness.Setup();

        Assert.Equal(first, harness.DirectOverDisjointSet());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ThroughTheContract_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.ThroughTheContract());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ForestByRankFullyCompressed_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.ForestByRankFullyCompressed());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ForestBySizeHalved_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.ForestBySizeHalved());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ForestBySizeFullyCompressed_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.ForestBySizeFullyCompressed());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SignedSizes_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.SignedSizes());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ForestByRankUncompressed_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.ForestByRankUncompressed());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ForestNaiveUncompressed_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.ForestNaiveUncompressed());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void QuickFindLabels_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.QuickFindLabels());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Reachability_AnswersTheDirectBaseline(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.DirectOverDisjointSet(), harness.Reachability());
    }

    private static DisjointSetsBenchmarks BuildHarness(UnionScript script, int count)
    {
        var harness = new DisjointSetsBenchmarks { Script = script, Count = count };
        harness.Setup();

        return harness;
    }
}
