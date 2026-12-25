using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// The dedicated children view: right first, absent children skipped, and an index past them refused.
public sealed partial class RightToLeftBinaryChildrenTests
{
    [Fact]
    public void Count_SkipsAnAbsentChild() => Assert.Equal(1, new RightToLeftBinaryChildren(-1, 4).Count);

    [Fact]
    public void Get_ReadsTheRightChildFirst()
    {
        var children = new RightToLeftBinaryChildren(3, 4);

        Assert.Equal([4, 3], Enumerable.Range(0, children.Count).Select(children.Get));
    }

    [Fact]
    public void Get_AnIndexPastTheChildren_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new RightToLeftBinaryChildren(3, -1).Get(1));
}
