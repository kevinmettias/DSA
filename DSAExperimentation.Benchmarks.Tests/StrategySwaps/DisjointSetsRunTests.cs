using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The experiment's loop answers each query after its union, through the contract and directly alike.
public sealed partial class DisjointSetsRunTests
{
    private const int Count = 4;

    [Fact]
    public void Of_TheChain_ConnectsEveryQuery() =>
        Assert.All(DisjointSetsRun.Of(new DisjointSet(Count), DisjointSetsWorkload.Build(UnionScript.Chain, Count)), Assert.True);

    [Fact]
    public void Direct_TheChain_ConnectsEveryQuery() =>
        Assert.All(DisjointSetsRun.Direct(new DisjointSet(Count), DisjointSetsWorkload.Build(UnionScript.Chain, Count)), Assert.True);
}
