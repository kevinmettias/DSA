using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Forests;

// Quick-find's union relabels every member of the second set with the first's label, so a find afterwards is the
// first set's label for all of them. The contract suite holds the rest.
public sealed partial class QuickFindTests
{
    [Fact]
    public void Union_RelabelsEveryMemberOfTheSecondSet()
    {
        var sets = new QuickFind(4);
        sets.Union(2, 3);

        sets.Union(0, 3);

        Assert.Equal([0, 1, 0, 0], Enumerable.Range(0, 4).Select(sets.Find));
    }

    [Fact]
    public void Find_ASingleton_IsItsOwnLabel() => Assert.Equal(2, new QuickFind(3).Find(2));

    [Fact]
    public void IsConnected_AfterAUnion_IsTrue()
    {
        var sets = new QuickFind(3);
        sets.Union(0, 2);

        Assert.True(sets.IsConnected(2, 0));
    }

    [Fact]
    public void Count_IsTheElementCount() => Assert.Equal(3, new QuickFind(3).Count);

    [Fact]
    public void QuickFind_ANegativeCount_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new QuickFind(-1));
}
