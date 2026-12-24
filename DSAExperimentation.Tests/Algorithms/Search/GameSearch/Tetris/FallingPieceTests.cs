using DSAExperimentation.Algorithms.Search.GameSearch.Tetris;
using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Tetris;

// Where pieces enter, the moves open at the top of a well, against its wall and on its floor, and
// fitting read against the well's own rule, cell by cell.
public sealed partial class FallingPieceTests
{
    [Fact]
    public void Entry_EachPiece_IsTheGuidelinesColumn() =>
        Assert.Equal([3, 4, 3, 3, 3, 3, 3], Tetrominoes.OneSided.Select(piece => new FallingPiece<SuperRotation>(TetrisWell.Standard(), piece).Entry.Column));

    [Fact]
    public void Next_AnOInACorner_OnlyMovesOut()
    {
        // At the top left: right, down, and the two turns that leave an O where it is.
        var falling = new FallingPiece<SuperRotation>(new(4, 3), Tetrominoes.O);
        var corner = new PiecePlacement(0, 0, 0);

        Assert.Equal(
            [new(0, 0, 1), new(0, 1, 0), new(1, 0, 0), new(3, 0, 0)],
            Enumerable.Range(0, falling.MoveCount(corner)).Select(move => falling.Next(corner, move)));
        Assert.Throws<ArgumentOutOfRangeException>(() => falling.Next(corner, 4));
        Assert.False(falling.Rests(corner));
        Assert.True(falling.Rests(new(0, 1, 0)));
    }

    [Fact]
    public void Fits_EveryPlaceOfEveryOrientation_IsTheWellsOwnAnswer()
    {
        var well = WellDrawing.Of("......", "#.....", "##...#", "#..#.#");

        foreach (var piece in Tetrominoes.OneSided)
        {
            var falling = new FallingPiece<SuperRotation>(well, piece);

            for (var place = 0; place < 4 * 7 * 8; place++)
            {
                var placement = new PiecePlacement(place % 4, (place / 4 % 7) - 1, (place / 28) - 1);
                Assert.Equal(well.Fits(piece.Turned(placement.Turns), placement.Row, placement.Column), falling.Fits(placement));
            }
        }
    }
}
