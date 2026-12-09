using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The keyed workload: one word per element, and the integer script's unions named by those words.
public sealed partial class KeyedDisjointSetsWorkloadTests
{
    private const int Count = 12;

    [Fact]
    public void Build_OneDistinctWordPerElement() => Assert.Equal(Count, KeyedDisjointSetsWorkload.Build(UnionScript.RandomPairs, Count).Keys.Distinct().Count());

    [Fact]
    public void Build_TheUnionsAreTheIntegerScriptsNamed()
    {
        var keyed = KeyedDisjointSetsWorkload.Build(UnionScript.Chain, Count);
        var elements = DisjointSetsWorkload.Build(UnionScript.Chain, Count);

        Assert.Equal(elements.Unions.Select(union => (keyed.Keys[union.First], keyed.Keys[union.Second])), keyed.Unions);
    }
}
