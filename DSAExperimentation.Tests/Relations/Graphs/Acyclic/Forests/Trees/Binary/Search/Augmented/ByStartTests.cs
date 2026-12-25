using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The composed interval tree's order: starts decide, arrival decides between equal starts, and the end never does.
public sealed partial class ByStartTests
{
    [Fact]
    public void Compare_DifferentStarts_TheStartsDecide() =>
        Assert.True(default(ByStart).Compare(new(1, 9, 5), new(2, 3, 0)) < 0);

    [Fact]
    public void Compare_EqualStarts_TheEarlierArrivalIsFirst() =>
        Assert.True(default(ByStart).Compare(new(4, 9, 0), new(4, 5, 1)) < 0);

    [Fact]
    public void Compare_TheSameKeptInterval_IsEqual() =>
        Assert.Equal(0, default(ByStart).Compare(new(4, 9, 3), new(4, 9, 3)));
}
