using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// The triangular grid held to its geometry: each triangle is given its three corners in the plane, an
// up triangle in row r and column c at (c, r + 1), (c + 2, r + 1) and (c + 1, r) with x doubled, a down
// one at (c, r), (c + 2, r) and (c + 1, r + 1), and on bounded grids its edge neighbors are exactly the
// triangles sharing two corners and its vertex neighbors exactly those sharing one or more. A cell
// inside has 3 and 12; an edge neighbor points the other way; on a torus every cell has 3 and 12, each
// neighboring it back; and a torus with an odd side is refused.
public sealed partial class TriangularGridTests
{
    [Theory]
    [InlineData(5, 7)]
    [InlineData(4, 6)]
    [InlineData(1, 9)]
    public void AddNeighbors_OnABoundedGrid_AreTheTrianglesSharingCorners(int rows, int columns)
    {
        var grid = new TriangularGrid(rows, columns, wraps: false);

        for (var cell = 0; cell < grid.CellCount; cell++)
        {
            Assert.Equal(SharingCorners(grid, cell, atLeast: 2), Neighbors(grid, cell, TriangleAdjacency.Edge).ToHashSet());
            Assert.Equal(SharingCorners(grid, cell, atLeast: 1), Neighbors(grid, cell, TriangleAdjacency.Vertex).ToHashSet());
        }
    }

    [Theory]
    [InlineData(TriangleAdjacency.Edge, 3)]
    [InlineData(TriangleAdjacency.Vertex, 12)]
    public void AddNeighbors_ACellInside_HasThreeAcrossEdgesAndTwelveAtVertices(TriangleAdjacency adjacency, int count) =>
        Assert.Equal(count, Neighbors(new TriangularGrid(5, 7, wraps: false), (2 * 7) + 3, adjacency).Count);

    [Fact]
    public void AddNeighbors_AcrossAnEdge_PointsTheOtherWay()
    {
        var grid = new TriangularGrid(4, 6, wraps: true);

        for (var cell = 0; cell < grid.CellCount; cell++)
        {
            Assert.All(Neighbors(grid, cell, TriangleAdjacency.Edge), neighbor => Assert.NotEqual(grid.PointsUp(cell), grid.PointsUp(neighbor)));
        }
    }

    [Theory]
    [InlineData(TriangleAdjacency.Edge, 3)]
    [InlineData(TriangleAdjacency.Vertex, 12)]
    public void AddNeighbors_OnATorus_EveryCellHasItsNeighborsAndIsTheirs(TriangleAdjacency adjacency, int count)
    {
        var grid = new TriangularGrid(6, 8, wraps: true);

        for (var cell = 0; cell < grid.CellCount; cell++)
        {
            var neighbors = Neighbors(grid, cell, adjacency);

            Assert.Equal(count, neighbors.Distinct().Count());
            Assert.All(neighbors, neighbor => Assert.Contains(cell, Neighbors(grid, neighbor, adjacency)));
        }
    }

    [Fact]
    public void PointsUp_IsTheParityOfRowAndColumn() =>
        Assert.Equal([true, false, true, false, false, true, false, true], Enumerable.Range(0, 8).Select(new TriangularGrid(2, 4, wraps: false).PointsUp));

    [Theory]
    [InlineData(3, 4)]
    [InlineData(4, 5)]
    public void Constructor_ATorusWithAnOddSide_Throws(int rows, int columns) =>
        Assert.Throws<ArgumentException>(() => new TriangularGrid(rows, columns, wraps: true));

    [Fact]
    public void DefaultValue_IsTheGridOfOneTriangle()
    {
        var grid = default(TriangularGrid);

        Assert.Equal((1, 1, 1, false), (grid.Rows, grid.Columns, grid.CellCount, grid.Wraps));
        Assert.True(grid.PointsUp(0));
        Assert.Empty(Neighbors(grid, 0, TriangleAdjacency.Vertex));
    }

    private static List<int> Neighbors(TriangularGrid grid, int cell, TriangleAdjacency adjacency)
    {
        var neighbors = new List<int>();
        grid.AddNeighbors(cell, adjacency, neighbors);
        return neighbors;
    }

    // Every other triangle of the grid sharing at least the given number of corners with the cell.
    private static HashSet<int> SharingCorners(TriangularGrid grid, int cell, int atLeast)
    {
        var corners = Corners(grid, cell);

        return [.. Enumerable.Range(0, grid.CellCount).Where(other => other != cell && Corners(grid, other).Intersect(corners).Count() >= atLeast)];
    }

    private static (int X, int Y)[] Corners(TriangularGrid grid, int cell)
    {
        var (row, column) = (cell / grid.Columns, cell % grid.Columns);

        return grid.PointsUp(cell)
            ? [(column, row + 1), (column + 2, row + 1), (column + 1, row)]
            : [(column, row), (column + 2, row), (column + 1, row + 1)];
    }
}
