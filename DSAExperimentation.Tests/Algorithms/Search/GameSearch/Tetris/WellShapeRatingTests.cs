using DSAExperimentation.Algorithms.Search.GameSearch.Tetris;
using DSAExperimentation.Domain.Games.Tetris;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Tetris;

// The features of one small well counted by hand.
public sealed partial class WellShapeRatingTests
{
    private static readonly string[] Drawing =
    [
        ".....",
        "#....",
        "#.#..",
        "#.##.",
        "..##.",
    ];

    [Fact]
    public void RowChanges_AreCountedBetweenTheWalls()
    {
        // 2 for the empty row, then 1+1 (wall to #, #. , .wall): #.... has 2, #.#.. 4, #.##. 4, ..##. 4.
        Assert.Equal(2 + 2 + 4 + 4 + 4, WellShapeRating.RowChanges(WellDrawing.Of(Drawing)));
        Assert.Equal(20, WellShapeRating.RowChanges(new TetrisWell(5, 10)));
    }

    [Fact]
    public void ColumnChanges_AreCountedFromTheSkyToTheFloor()
    {
        // Column 0 is empty, filled, empty, floor: 3; the others change once each.
        Assert.Equal(3 + 1 + 1 + 1 + 1, WellShapeRating.ColumnChanges(WellDrawing.Of(Drawing)));
    }

    [Fact]
    public void Holes_AreTheCoveredEmptyCells() => Assert.Equal(1, WellShapeRating.Holes(WellDrawing.Of(Drawing)));

    [Fact]
    public void WellDepths_CountEachWellCellDownToTheNextFilled()
    {
        // Column 1 lies between columns 0 and 2 on rows 2 and 3, with 3 and 2 empty cells from there
        // down; column 4 between column 3 and the wall on rows 3 and 4, with 2 and 1.
        Assert.Equal(3 + 2 + 2 + 1, WellShapeRating.WellDepths(WellDrawing.Of(Drawing)));
    }

    [Fact]
    public void Rate_IsTheWeightedSum()
    {
        var rated = default(WellShapeRating).Rate(WellDrawing.Of(Drawing), new PieceLanding(2.5, 2, 3));

        Assert.Equal((2 * 3) - 2.5 - 16 - 7 - (4 * 1) - 8, rated);
    }
}
