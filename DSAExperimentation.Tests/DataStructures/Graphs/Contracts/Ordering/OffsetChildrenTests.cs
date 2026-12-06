using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Contracts.Ordering;

// The flat-table children view the array-and-index witnesses return, held to its slice: Count is the
// slice's length, Get reads the table from the offset in order, and a position outside the slice is
// refused rather than read from a neighbouring vertex's children.
public sealed partial class OffsetChildrenTests
{
    private static readonly int[] Table = [3, 5, 7, 11];

    [Fact]
    public void Count_IsTheSlicesLength() => Assert.Equal(2, new OffsetChildren(Table, 1, 2).Count);

    [Fact]
    public void Count_EmptySlice_IsZero() => Assert.Equal(0, new OffsetChildren(Table, 3, 0).Count);

    [Fact]
    public void Get_ReadsTheTableFromTheOffsetInOrder()
    {
        var children = new OffsetChildren(Table, 1, 2);

        Assert.Equal(5, children.Get(0));
        Assert.Equal(7, children.Get(1));
    }

    [Fact]
    public void Get_IndexOutsideTheSlice_Throws()
    {
        Assert.Throws<IndexOutOfRangeException>(() => new OffsetChildren(Table, 0, 1).Get(1));
        Assert.Throws<IndexOutOfRangeException>(() => new OffsetChildren(Table, 0, 1).Get(-1));
    }
}
