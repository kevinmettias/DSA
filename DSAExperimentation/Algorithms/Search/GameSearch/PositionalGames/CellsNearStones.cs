using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;

namespace DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;

// The open cells within a few steps of a stone, the usual candidates in Gomoku: a stone out of reach of
// every other makes no line with any. On the empty board the middle cell is the one candidate, and when
// no open cell is near a stone, as holes in a board allow, every open cell is. The reach is kept less one, so the default
// value of the type is the shortest reach.
/// <summary>Keeps an m,n,k game's moves within a number of steps of a stone.</summary>
/// <typeparam name="TShape">The board's columns and rows, and how many in a row win.</typeparam>
/// <typeparam name="TOverline">Whether a run longer than k wins.</typeparam>
public readonly struct CellsNearStones<TShape, TOverline> : ICandidateMoves<Bitboard256Position>
    where TShape : struct, IMnkShape
    where TOverline : struct, IOverlineRule
{
    private readonly InARowGame<TShape, TOverline> _game;
    private readonly int _reachLessOne;

    /// <summary>Initializes the candidates of a game.</summary>
    /// <param name="game">The game whose moves to choose from.</param>
    /// <param name="reach">How many king's steps from a stone a candidate may lie, at least 1.</param>
    public CellsNearStones(InARowGame<TShape, TOverline> game, int reach)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(reach, 1);
        _game = game;
        _reachLessOne = reach - 1;
    }

    /// <summary>How many king's steps from a stone a candidate may lie; 1 by default.</summary>
    public int Reach => _reachLessOne + 1;

    /// <inheritdoc/>
    public int Count(Bitboard256Position state) => Near(state).Count;

    /// <inheritdoc/>
    public int MoveOf(Bitboard256Position state, int candidate) =>
        _game.OpenCells(state).CountBelow(Near(state).NthCell(candidate));

    private Bitboard256 Near(Bitboard256Position state)
    {
        var open = _game.OpenCells(state);
        var middle = Bitboard256.Cell(InARowLines<TShape, TOverline>.BitOf(MnkGame<TShape>.CellAt(TShape.Rows >> 1, TShape.Columns >> 1)));
        var reached = state.Claimed;

        for (var step = 0; step < Reach; step++)
        {
            reached |= _game.Lines.Around(reached);
        }

        var near = (reached.IsEmpty ? middle : reached) & open;

        return near.IsEmpty ? open : near;
    }
}
