using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// Linking by rank puts the lower rank under the higher and, on a tie, the second under the first, raising its rank.
public sealed partial class LinkByRankTests
{
    [Fact]
    public void Link_ATie_PutsTheSecondUnderAndRaisesTheFirst()
    {
        var (parent, weight) = (new[] { 0, 1 }, new[] { 0, 0 });

        LinkByRank.Link(parent, weight, 0, 1);

        Assert.Equal((0, 1), (parent[1], weight[0]));
    }

    [Fact]
    public void Link_TheLowerRank_GoesUnder()
    {
        var (parent, weight) = (new[] { 0, 1 }, new[] { 0, 1 });

        LinkByRank.Link(parent, weight, 0, 1);

        Assert.Equal(1, parent[0]);
    }

    [Fact]
    public void InitialWeight_IsRankZero() => Assert.Equal(0, LinkByRank.InitialWeight);
}
