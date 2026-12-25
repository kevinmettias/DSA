using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// Naive linking puts the second root under the first, whatever either tree holds.
public sealed partial class LinkNaivelyTests
{
    [Fact]
    public void Link_TheSecondRoot_GoesUnderTheFirst()
    {
        var parent = new[] { 0, 1 };

        LinkNaively.Link(parent, [0, 0], 1, 0);

        Assert.Equal(1, parent[0]);
    }

    [Fact]
    public void InitialWeight_IsZero() => Assert.Equal(0, LinkNaively.InitialWeight);
}
