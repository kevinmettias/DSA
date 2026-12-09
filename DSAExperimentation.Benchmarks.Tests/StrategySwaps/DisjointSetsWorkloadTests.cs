using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The disjoint-sets workload: the chain unites each element with the next and queries from element 0; random pairs
// give one union and one query per step, the same from build to build.
public sealed partial class DisjointSetsWorkloadTests
{
    private const int Count = 5;

    private static readonly (int First, int Second)[] ChainUnions = [(1, 0), (2, 1), (3, 2), (4, 3)];

    private static readonly (int First, int Second)[] ChainQueries = [(0, 1), (0, 2), (0, 3), (0, 4)];

    [Fact]
    public void Build_TheChain_UnitesEachElementWithTheNext() =>
        Assert.Equal(ChainUnions, DisjointSetsWorkload.Build(UnionScript.Chain, Count).Unions);

    [Fact]
    public void Build_TheChain_QueriesFromElementZero() =>
        Assert.Equal(ChainQueries, DisjointSetsWorkload.Build(UnionScript.Chain, Count).Queries);

    [Fact]
    public void Build_RandomPairs_IsTheSameFromBuildToBuild() =>
        Assert.Equal(DisjointSetsWorkload.Build(UnionScript.RandomPairs, Count).Unions, DisjointSetsWorkload.Build(UnionScript.RandomPairs, Count).Unions);

    [Fact]
    public void Count_IsTheElementCount() => Assert.Equal(Count, DisjointSetsWorkload.Build(UnionScript.RandomPairs, Count).Count);
}
