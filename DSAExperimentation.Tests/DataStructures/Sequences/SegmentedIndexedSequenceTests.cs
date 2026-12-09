using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences;

// SegmentedIndexedSequence, the segments as a mutable random-access sequence: each member once; the mutable sequence contract suite holds the
// laws over values that cross several segments.
public sealed partial class SegmentedIndexedSequenceTests
{
    [Fact]
    public void Length_IsTheValuesCount() => Assert.Equal(3, new SegmentedIndexedSequence<int>([3, 1, 2]).Length);

    [Fact]
    public void Get_ReadsTheValueAtAnIndex() => Assert.Equal(1, new SegmentedIndexedSequence<int>([3, 1, 2]).Get(1));

    [Fact]
    public void Set_ThenGet_SeesTheWrite()
    {
        var sequence = new SegmentedIndexedSequence<int>([3, 1, 2]);
        sequence.Set(2, 9);

        Assert.Equal(9, sequence.Get(2));
    }
}
