using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

using DenseDistances = DSAExperimentation.DataStructures.Graphs.Contracts.Properties.DenseVertexMap<
    DSAExperimentation.DataStructures.Graphs.Grids.GridCell, int, DSAExperimentation.DataStructures.Graphs.Grids.GridVertices>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// The universe walks filling a caller's property map: over GridVertices a DenseVertexMap keeps one slot
// per open cell, and every open cell must read as the dictionary form reads it - including the cells a
// wall cuts off from the roots, which stay unset rather than reading as zero.
public sealed class BreadthFirstDistancesDenseMapTests
{
    [Fact]
    public void From_IntoADenseMap_AgreesWithTheDictionaryForm()
    {
        var grid = SplitBoard();
        var vertices = new GridVertices(grid);
        var distances = new DenseDistances(vertices);

        BreadthFirstDistances.From<GridSuccessors, GridVertices, GridCell, CellChildren, DenseDistances>(
            new GridSuccessors(grid), vertices, new GridCell(0, 0), distances);
        var expected = BreadthFirstDistances.From<GridSuccessors, GridVertices, GridCell, CellChildren>(
            new GridSuccessors(grid), vertices, new GridCell(0, 0));

        AssertSameOverTheUniverse(vertices, expected, distances);
        Assert.False(distances.TryGetValue(new GridCell(1, 4), out _));
    }

    [Fact]
    public void FromAll_IntoADenseMap_AgreesWithTheDictionaryForm()
    {
        var grid = SplitBoard();
        var vertices = new GridVertices(grid);
        var distances = new DenseDistances(vertices);
        GridCell[] roots = [new(0, 0), new(2, 1)];

        BreadthFirstDistances.FromAll<GridSuccessors, GridVertices, GridCell, CellChildren, DenseDistances>(
            new GridSuccessors(grid), vertices, roots, distances);
        var expected = BreadthFirstDistances.FromAll<GridSuccessors, GridVertices, GridCell, CellChildren>(
            new GridSuccessors(grid), vertices, roots);

        AssertSameOverTheUniverse(vertices, expected, distances);
    }

    private static void AssertSameOverTheUniverse(GridVertices vertices, Dictionary<GridCell, int> expected, DenseDistances actual)
    {
        for (var index = 0; index < vertices.Count; index++)
        {
            var cell = vertices.VertexAt(index);
            Assert.Equal(expected.TryGetValue(cell, out var want), actual.TryGetValue(cell, out var got));
            Assert.Equal(want, got);
        }
    }

    // . . # . .
    // . . # . .
    // . . # . .   - the wall column cuts the two right columns off from the left.
    private static Grid SplitBoard() => new(new[,]
    {
        { true, true, false, true, true },
        { true, true, false, true, true },
        { true, true, false, true, true },
    });
}
