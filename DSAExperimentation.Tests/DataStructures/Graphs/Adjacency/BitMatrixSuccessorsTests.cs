using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The bit matrix holds a repeated edge once and answers in ascending order across its row's words.
public sealed partial class BitMatrixSuccessorsTests
{
    [Fact]
    public void Of_ARepeatedEdge_HoldsItOnce() => Assert.Equal(2, BitMatrixSuccessors.Of(70, [(5, 66), (5, 2), (5, 66)]).Successors(5).Count);

    [Fact]
    public void Successors_TargetsInTwoWords_AreAscending()
    {
        var children = BitMatrixSuccessors.Of(70, [(5, 66), (5, 2)]).Successors(5);

        Assert.Equal([2, 66], Enumerable.Range(0, children.Count).Select(children.Get));
    }
}
