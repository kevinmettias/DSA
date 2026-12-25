using DSAExperimentation.Domain.Games.Tetris;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Tests.Domain.Games.Tetris;

// Pieces falling as the game drops them: an I lying flat on the floor, an upright I against the right
// wall, a piece resting on another, a filled row vanishing with the rows above moving down, four rows
// at once to an upright I (a tetris), a T placed by its box, and a piece that cannot enter ending the
// game. Rows are numbered from the top, as the grid numbers them.
public sealed partial class TetrisWellTests
{
    private const int Bottom = 19;

    [Fact]
    public void Standard_IsTenColumnsByTwentyRows()
    {
        var well = TetrisWell.Standard();

        Assert.Equal((10, 20), (well.Columns, well.Rows));
    }

    [Fact]
    public void Drop_AFlatIOnAnEmptyWell_LandsOnTheFloor()
    {
        var well = TetrisWell.Standard();

        Assert.Equal(0, well.Drop(Tetrominoes.I, 0));
        Assert.All(Enumerable.Range(0, 4), column => Assert.True(well.IsFilled(Bottom, column)));
        Assert.False(well.IsFilled(Bottom, 4));
    }

    [Fact]
    public void Drop_AnUprightIAgainstTheWall_FillsFourRowsOfOneColumn()
    {
        var well = TetrisWell.Standard();

        well.Drop(Tetrominoes.I.Turned(1), 9);

        Assert.All(Enumerable.Range(16, 4), row => Assert.True(well.IsFilled(row, 9)));
        Assert.False(well.IsFilled(15, 9));
    }

    [Fact]
    public void LandingRow_APieceOnAnother_RestsOnIt()
    {
        var well = TetrisWell.Standard();
        well.Drop(Tetrominoes.O, 0);

        Assert.Equal(17, well.LandingRow(Tetrominoes.I, 0));
        Assert.Equal(Bottom, well.LandingRow(Tetrominoes.I, 2));
    }

    [Fact]
    public void Drop_FillingTheBottomRow_ClearsOneRow() =>
        Assert.Equal(1, BottomRowOpenAtTheRight().Drop(Tetrominoes.O, 8));

    [Fact]
    public void Drop_FillingTheBottomRow_MovesTheRowAboveDown()
    {
        // The O's upper half is all that stays, now on the floor.
        var well = BottomRowOpenAtTheRight();
        well.Drop(Tetrominoes.O, 8);

        Assert.Equal(
            [false, false, false, false, false, false, false, false, true, true],
            Enumerable.Range(0, 10).Select(column => well.IsFilled(Bottom, column)));
        Assert.False(well.IsFilled(Bottom - 1, 8));
    }

    [Fact]
    public void Drop_AnUprightIIntoAFourRowGap_ClearsFourRows()
    {
        var well = TetrisWell.Standard();

        for (var row = 0; row < 4; row++)
        {
            well.Drop(Tetrominoes.I, 0);
            well.Drop(Tetrominoes.I, 4);
        }

        well.Drop(Tetrominoes.I.Turned(1), 8);

        Assert.Equal(4, well.Drop(Tetrominoes.I.Turned(1), 9));
        Assert.All(Enumerable.Range(0, 10), column => Assert.False(well.IsFilled(Bottom, column)));
    }

    [Fact]
    public void Drop_AT_IsPlacedByItsBox()
    {
        // The T's first cell is its top square, so its stem pokes up from the middle of its box.
        var well = new TetrisWell(5, 4);

        well.Drop(Tetrominoes.T, 1);

        Assert.True(well.IsFilled(2, 2));
        Assert.True(well.IsFilled(3, 1) && well.IsFilled(3, 2) && well.IsFilled(3, 3));
        Assert.False(well.IsFilled(2, 1));
    }

    [Fact]
    public void Drop_APieceThatCannotEnter_EndsTheGame()
    {
        var well = new TetrisWell(4, 2);

        Assert.Equal(0, well.Drop(Tetrominoes.O, 0));
        Assert.Equal(-1, well.Drop(Tetrominoes.O, 0));
        Assert.Equal(-1, well.LandingRow(Tetrominoes.O, 0));
    }

    [Fact]
    public void Fits_OutsideTheWall_IsFalse()
    {
        var well = TetrisWell.Standard();

        Assert.False(well.Fits(Tetrominoes.I, 0, 7));
        Assert.True(well.Fits(Tetrominoes.I, 0, 6));
        Assert.False(well.Fits(Tetrominoes.I, 0, -1));
        Assert.False(well.Fits(Tetrominoes.I.Turned(1), 17, 0));
    }

    [Fact]
    public void Constructor_MoreThanSixtyFourColumns_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new TetrisWell(65, 20));

    // Two flat I's on the floor, leaving its two rightmost cells open.
    private static TetrisWell BottomRowOpenAtTheRight()
    {
        var well = TetrisWell.Standard();
        well.Drop(Tetrominoes.I, 0);
        well.Drop(Tetrominoes.I, 4);
        return well;
    }

    [Fact]
    public void Lock_UnderAnOverhang_FillsAndClearsAsADropDoes()
    {
        // Two wells of four columns: an O locked where it would land is the O dropped.
        var (locked, dropped) = (new TetrisWell(4, 6), new TetrisWell(4, 6));
        locked.Lock(Tetrominoes.O, 4, 0);
        dropped.Drop(Tetrominoes.O, 0);

        Assert.Equal(2, locked.Lock(Tetrominoes.O, 4, 2));
        Assert.Equal(2, dropped.Drop(Tetrominoes.O, 2));
        Assert.All(Enumerable.Range(0, 6), row => Assert.Equal(dropped.FilledColumns(row), locked.FilledColumns(row)));
        Assert.Throws<ArgumentException>(() => locked.Lock(Tetrominoes.O, 5, 0));
    }

    [Fact]
    public void Copy_ChangedAfterwards_LeavesTheWellAsItWas()
    {
        var well = new TetrisWell(4, 4);
        well.Drop(Tetrominoes.O, 1);
        var copy = well.Copy();
        copy.Drop(Tetrominoes.O, 1);

        Assert.Equal([0UL, 0UL, 0b0110UL, 0b0110UL], Enumerable.Range(0, 4).Select(well.FilledColumns));
        Assert.Equal([0b0110UL, 0b0110UL, 0b0110UL, 0b0110UL], Enumerable.Range(0, 4).Select(copy.FilledColumns));
    }
}
