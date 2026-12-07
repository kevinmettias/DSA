using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;

namespace DSAExperimentation.Tests.Domain.Games.PositionalGames.InARow.Quarto;

// The classic game's sixteen pieces and ten lines; a full line wins when its pieces all have an
// attribute or all lack one, and not when every attribute is split or a cell is empty; and pieces
// read back from where they were placed.
public sealed partial class QuartoRulesTests
{
    [Fact]
    public void Classic_HasSixteenPiecesAndTenLines()
    {
        Assert.Equal(16, QuartoRules<ClassicQuarto>.PieceCount);
        Assert.Equal(10, MnkGame<ClassicQuarto>.Lines.Count);
    }

    [Fact]
    public void PieceAt_ReadsBackWhatPlaceWrote()
    {
        var board = QuartoRules<ClassicQuarto>.Place(QuartoRules<ClassicQuarto>.Place(0, 0, 0b1010), 15, 0b0111);

        Assert.Equal(0b1010, QuartoRules<ClassicQuarto>.PieceAt(board, 0));
        Assert.Equal(0b0111, QuartoRules<ClassicQuarto>.PieceAt(board, 15));
        Assert.Equal(0, QuartoRules<ClassicQuarto>.PieceAt(board, 7));
    }

    [Theory]
    [InlineData(new[] { 0b0001, 0b0011, 0b0101, 0b1111 }, true)]
    [InlineData(new[] { 0b1110, 0b0110, 0b1010, 0b0000 }, true)]
    [InlineData(new[] { 0b0001, 0b0010, 0b0100, 0b1000 }, false)]
    [InlineData(new[] { 0b0000, 0b1111, 0b0011, 0b1100 }, false)]
    public void HasWinningLine_TopRow_WinsWhenThePiecesShareAnAttribute(int[] pieces, bool expected)
    {
        var (board, occupied) = TopRow(pieces);

        Assert.Equal(expected, QuartoRules<ClassicQuarto>.HasWinningLine(board, occupied));
    }

    [Fact]
    public void HasWinningLine_ALineWithAnEmptyCell_DoesNotWin()
    {
        var (board, occupied) = TopRow([0b0001, 0b0011, 0b0101, 0b1111]);

        Assert.False(QuartoRules<ClassicQuarto>.HasWinningLine(board, occupied & ~(1UL << 3)));
    }

    [Fact]
    public void HasWinningLine_TheDiagonal_Counts()
    {
        var board = 0UL;
        var occupied = 0UL;

        foreach (var (cell, piece) in new[] { (0, 0b1000), (5, 0b1001), (10, 0b1100), (15, 0b1111) })
        {
            board = QuartoRules<ClassicQuarto>.Place(board, cell, piece);
            occupied |= 1UL << cell;
        }

        Assert.True(QuartoRules<ClassicQuarto>.HasWinningLine(board, occupied));
    }

    private static (ulong Board, ulong Occupied) TopRow(int[] pieces)
    {
        var board = 0UL;

        for (var cell = 0; cell < pieces.Length; cell++)
        {
            board = QuartoRules<ClassicQuarto>.Place(board, cell, pieces[cell]);
        }

        return (board, (1UL << pieces.Length) - 1);
    }
}
