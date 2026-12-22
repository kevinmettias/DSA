using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.Pentago;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Domain.Games.PositionalGames.InARow.Pentago;

// A move places a marble and turns a block, both players' marbles in it; a marble that makes five
// wins before any turn; the game ends at a line or a full board; a finished position is a win for
// the mover when only they hold a line, a loss when only the opponent does, and a draw when both
// do. A one-ply search finds a waiting fifth marble.
public sealed partial class PentagoGameTests
{
    private const int TurnsPerCell = 8;
    private const int Cells = 36;

    private static readonly PentagoGame<ClassicPentago> Game = default;

    [Fact]
    public void MoveCount_EmptyBoard_IsEightTurnsPerCell() =>
        Assert.Equal(Cells * TurnsPerCell, Game.MoveCount(default));

    [Fact]
    public void Next_AMovePastTheLastEmptyCell_PlacesNothing() =>
        Assert.Equal(default, Game.Next(default, Game.MoveCount(default)));

    [Fact]
    public void Next_PlacesThenTurnsBothPlayersMarbles()
    {
        // The mover's marble goes on cell 0, then block 0 turns clockwise: cell 0 to 2 and the
        // opponent's cell 1 to 8. The result is from the opponent's side.
        var start = new BitboardPosition(0, 1UL << 1, IsLost: false);
        var moveOnCellZeroTurningBlockZeroClockwise = 0;

        var next = Game.Next(start, moveOnCellZeroTurningBlockZeroClockwise);

        Assert.Equal(new BitboardPosition(1UL << 8, 1UL << 2, IsLost: false), next);
    }

    [Fact]
    public void Next_NumbersMovesByEmptyCellThenBlockThenDirection()
    {
        // Move 8 * 2 + 2 * 3 + 1: the third empty cell (cell 2), block 3 anticlockwise, which leaves
        // block 0 alone.
        var next = Game.Next(default, (TurnsPerCell * 2) + (2 * 3) + 1);

        Assert.Equal(new BitboardPosition(0, 1UL << 2, IsLost: false), next);
    }

    [Fact]
    public void Next_AMarbleThatMakesFive_WinsBeforeAnyTurn()
    {
        // Four along the top row and the fifth placed on cell 4, the first empty cell: the turn of
        // block 0 that move names is not made.
        var start = new BitboardPosition(Mask(0, 1, 2, 3), Mask(30), IsLost: false);
        var placeOnFourTurnBlockZero = 0;

        var next = Game.Next(start, placeOnFourTurnBlockZero);

        Assert.Equal(Mask(0, 1, 2, 3, 4), next.Opponent);
        Assert.Equal(0, Game.MoveCount(next));
        Assert.Equal(-1, Game.ValueWhenOver(next));
    }

    [Fact]
    public void ValueWhenOver_IsWinLossOrDrawByWhoHoldsALine()
    {
        var line = Mask(0, 1, 2, 3, 4);
        var otherLine = Mask(30, 31, 32, 33, 34);

        Assert.Equal(1, Game.ValueWhenOver(new BitboardPosition(line, 0, IsLost: false)));
        Assert.Equal(-1, Game.ValueWhenOver(new BitboardPosition(0, line, IsLost: false)));
        Assert.Equal(0, Game.ValueWhenOver(new BitboardPosition(line, otherLine, IsLost: false)));
        Assert.Equal(0, Game.MoveCount(new BitboardPosition(line, otherLine, IsLost: false)));
    }

    [Fact]
    public void ValueToDepth_OnePly_FindsTheWaitingFifthMarble()
    {
        var start = new BitboardPosition(Mask(6, 7, 8, 9), Mask(30, 31), IsLost: false);

        Assert.Equal(1, Negamax.ValueToDepth<PentagoGame<ClassicPentago>, NoEstimate, BitboardPosition, int>(Game, default, start, 1));
    }

    private static ulong Mask(params int[] cells) => cells.Aggregate(0UL, (mask, cell) => mask | (1UL << cell));

    // Every unfinished position estimated as even, so only a finished one scores.
    private readonly struct NoEstimate : IStaticEvaluation<BitboardPosition, int>
    {
        public int Evaluate(BitboardPosition state) => 0;
    }
}
