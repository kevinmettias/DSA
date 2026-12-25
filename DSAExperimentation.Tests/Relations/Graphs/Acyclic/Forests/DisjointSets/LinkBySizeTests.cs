using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// Linking by size puts the smaller set under the larger and the survivor's size becomes the sum.
public sealed partial class LinkBySizeTests
{
    [Fact]
    public void Link_TheSmallerSecond_GoesUnderAndTheSizesSum()
    {
        var (parent, weight) = (new[] { 0, 1 }, new[] { 3, 1 });

        LinkBySize.Link(parent, weight, 0, 1);

        Assert.Equal((0, 4), (parent[1], weight[0]));
    }

    [Fact]
    public void Link_TheSmallerFirst_GoesUnderAndTheSizesSum()
    {
        var (parent, weight) = (new[] { 0, 1 }, new[] { 1, 3 });

        LinkBySize.Link(parent, weight, 0, 1);

        Assert.Equal((1, 4), (parent[0], weight[1]));
    }

    [Fact]
    public void InitialWeight_IsOneMember() => Assert.Equal(1, LinkBySize.InitialWeight);
}
