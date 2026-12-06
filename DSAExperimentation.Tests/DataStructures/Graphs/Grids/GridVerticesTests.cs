using DSAExperimentation.DataStructures.Graphs.Grids;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Grids;

// The laws the dense universe contract states, held to a board with blocked cells: an index names
// one open cell, the indices reach every open cell exactly once, and IndexOf inverts VertexAt in
// both directions. A blocked cell ranked as a vertex shows up in each of them.
public sealed partial class GridVerticesTests
{
    [Fact]
    public void Count_IsTheBoardsOpenCells()
        => Assert.Equal(6, new GridVertices(Board()).Count);

    [Fact]
    public void VertexAt_IsTheOpenCellsInRowMajorOrder()
    {
        var vertices = new GridVertices(Board());

        Assert.Equal(
            [
                new GridCell(0, 0),
                new GridCell(0, 1),
                new GridCell(1, 0),
                new GridCell(1, 2),
                new GridCell(2, 1),
                new GridCell(2, 2),
            ],
            Enumerable.Range(0, vertices.Count).Select(vertices.VertexAt));
    }

    [Fact]
    public void IndexOf_InvertsVertexAtInBothDirections()
    {
        var vertices = new GridVertices(Board());

        for (var index = 0; index < vertices.Count; index++)
        {
            Assert.Equal(index, vertices.IndexOf(vertices.VertexAt(index)));
        }

        foreach (var cell in OpenCells())
        {
            Assert.Equal(cell, vertices.VertexAt(vertices.IndexOf(cell)));
        }
    }

    [Fact]
    public void IndexOf_BlockedCell_IsNotAVertex()
        => Assert.Equal(-1, new GridVertices(Board()).IndexOf(new GridCell(0, 2)));

    [Fact]
    public void IndexOf_OffTheBoard_IsNotAVertex()
        => Assert.Equal(-1, new GridVertices(Board()).IndexOf(new GridCell(-1, 0)));

    [Fact]
    public void VertexAt_PastTheLastOpenCell_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new GridVertices(Board()).VertexAt(6));

    // Three walls, so the open cells are 6 of 9 and a scan that counted the rectangle - or skipped
    // the passability test - would disagree with every law above.
    private static Grid Board() => new(
        new bool[3, 3]
        {
            { true, true, false },
            { true, false, true },
            { false, true, true },
        });

    private static GridCell[] OpenCells() =>
    [
        new GridCell(0, 0),
        new GridCell(0, 1),
        new GridCell(1, 0),
        new GridCell(1, 2),
        new GridCell(2, 1),
        new GridCell(2, 2),
    ];
}
