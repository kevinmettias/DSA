using DSAExperimentation.DataStructures.Graphs.Grids;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Grids;

public sealed partial class CellChildrenTests
{
    [Fact]
    public void Count_CornerCell_HasTwoNeighbours()
        => Assert.Equal(2, new CellChildren(new Grid(3, 3), new GridCell(0, 0)).Count);

    [Fact]
    public void Count_InteriorCell_HasFourNeighbours()
        => Assert.Equal(4, new CellChildren(new Grid(3, 3), new GridCell(1, 1)).Count);

    [Fact]
    public void Count_ImpassableNeighboursAreExcluded()
    {
        var passable = new bool[1, 3];
        passable[0, 0] = true;
        passable[0, 1] = true;
        // (0,2) is a wall.

        Assert.Equal(1, new CellChildren(new Grid(passable), new GridCell(0, 1)).Count);
    }

    [Fact]
    public void Get_YieldsNeighboursInUpDownLeftRightOrder()
    {
        var children = new CellChildren(new Grid(3, 3), new GridCell(1, 1));

        var cells = Enumerable.Range(0, children.Count).Select(children.Get);

        Assert.Equal([new GridCell(0, 1), new GridCell(2, 1), new GridCell(1, 0), new GridCell(1, 2)], cells);
    }

    [Fact]
    public void Get_PastTheLastOpenNeighbour_Throws()
    {
        var children = new CellChildren(new Grid(3, 3), new GridCell(0, 0));

        // Only down and right are open here, so index 2 is past the end.
        Assert.Throws<IndexOutOfRangeException>(() => children.Get(2));
    }
}
