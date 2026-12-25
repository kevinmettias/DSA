using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The keyed loop asks each query after its union.
public sealed partial class KeyedDisjointSetsRunTests
{
    private static readonly string[] Keys = ["a", "b", "c"];
    private static readonly (string First, string Second)[] Unions = [("a", "b"), ("b", "b")];
    private static readonly (string First, string Second)[] Queries = [("b", "a"), ("a", "c")];
    private static readonly bool[] Answers = [true, false];

    [Fact]
    public void Of_EachQuery_SeesItsUnion() =>
        Assert.Equal(Answers, KeyedDisjointSetsRun.Of(new ParentMapForest<string>(Keys), new KeyedDisjointSetsWorkload(Keys, Unions, Queries)));
}
