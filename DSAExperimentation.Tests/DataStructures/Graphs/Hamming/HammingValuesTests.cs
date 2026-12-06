using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Hamming;

// The value representation's rank table: one rank per distinct string, in the order the values are
// given, plus the graph's root when its values omit it, and a lookup that inverts the order.
public sealed partial class HammingValuesTests
{
    [Fact]
    public void Count_KeepsOneRankPerDistinctValue()
        => Assert.Equal(2, HammingValues.Build(["ab", "cd", "ab"]).Count);

    [Fact]
    public void Build_RanksValuesInTheOrderGiven()
    {
        var values = HammingValues.Build(["ab", "cd", "ef"]);

        Assert.Equal(["ab", "cd", "ef"], Enumerable.Range(0, values.Count).Select(values.ValueAt));
    }

    [Fact]
    public void Build_GraphForm_AppendsTheRootWhenTheValuesOmitIt()
    {
        var graph = HammingGraph.Build("hit", ["hot"]);

        var values = HammingValues.Build(graph, ["hot"]);

        Assert.Equal(["hot", "hit"], Enumerable.Range(0, values.Count).Select(values.ValueAt));
    }

    [Fact]
    public void TryRankOf_AnswersTheValuesOwnRankAndNoOther()
    {
        var values = HammingValues.Build(["ab", "cd"]);

        Assert.True(values.TryRankOf("cd", out var rank));
        Assert.Equal(1, rank);
        Assert.False(values.TryRankOf("ef", out _));
    }

    [Fact]
    public void ValueAt_PastTheLastRank_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => HammingValues.Build(["ab"]).ValueAt(1));
}
