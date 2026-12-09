using DSAExperimentation.Algorithms.Graphs.Connectivity;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// The reachability partition's representative is the least element its component reaches, so it is canonical:
// the same whichever member is asked and in whichever order the unions came. The contract suite holds the rest.
public sealed partial class ReachabilityPartitionTests
{
    [Fact]
    public void Find_IsTheLeastElementOfTheComponent()
    {
        var sets = new ReachabilityPartition(5);
        sets.Union(4, 3);
        sets.Union(3, 1);

        Assert.Equal([1, 1, 1], new[] { 1, 3, 4 }.Select(sets.Find));
    }

    [Fact]
    public void Union_OfAnElementWithItself_AddsNothing()
    {
        var sets = new ReachabilityPartition(2);

        sets.Union(1, 1);

        Assert.Equal(1, sets.Find(1));
    }

    [Fact]
    public void IsConnected_AcrossTwoUnions_IsTrue()
    {
        var sets = new ReachabilityPartition(4);
        sets.Union(0, 1);
        sets.Union(1, 3);

        Assert.True(sets.IsConnected(0, 3));
    }

    [Fact]
    public void Count_IsTheElementCount() => Assert.Equal(4, new ReachabilityPartition(4).Count);

    [Fact]
    public void ReachabilityPartition_ANegativeCount_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ReachabilityPartition(-1));
}
