using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for KeyedDisjointSetsBenchmarks: under the chain every query is connected, and every other
// implementation answers exactly what the hand composition does.
public sealed partial class KeyedDisjointSetsBenchmarksTests
{
    private const int SmallCount = 1_000;

    public static TheoryData<UnionScript, int> Workloads { get; } = new()
    {
        { UnionScript.RandomPairs, 1_000 },
        { UnionScript.RandomPairs, 4_000 },
        { UnionScript.Chain, 1_000 },
        { UnionScript.Chain, 4_000 },
    };

    [Fact]
    public void Composed_UnderTheChain_ConnectsEveryQuery() => Assert.All(BuildHarness(UnionScript.Chain, SmallCount).Composed(), Assert.True);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(UnionScript.RandomPairs, SmallCount);
        var first = harness.Composed();
        harness.Setup();

        Assert.Equal(first, harness.Composed());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void IndexedChainedDisjointSet_AnswersTheComposition(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.Composed(), harness.IndexedChainedDisjointSet());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void IndexedDisjointSet_AnswersTheComposition(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.Composed(), harness.IndexedDisjointSet());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void IndexedForest_AnswersTheComposition(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.Composed(), harness.IndexedForest());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void IndexedQuickFind_AnswersTheComposition(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.Composed(), harness.IndexedQuickFind());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void IndexedSortedForest_AnswersTheComposition(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.Composed(), harness.IndexedSortedForest());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void ParentMap_AnswersTheComposition(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.Composed(), harness.ParentMap());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void MemberLists_AnswersTheComposition(UnionScript script, int count)
    {
        var harness = BuildHarness(script, count);

        Assert.Equal(harness.Composed(), harness.MemberLists());
    }

    private static KeyedDisjointSetsBenchmarks BuildHarness(UnionScript script, int count)
    {
        var harness = new KeyedDisjointSetsBenchmarks { Script = script, Count = count };
        harness.Setup();

        return harness;
    }
}
