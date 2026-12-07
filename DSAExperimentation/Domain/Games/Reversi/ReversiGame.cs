using System.Numerics;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Mathematics.GameTheory;

namespace DSAExperimentation.Domain.Games.Reversi;

// Reversi as a two-player alternating game a generic solver plays, over BitboardPosition: the
// mover's discs and the opponent's. A move is a legal cell, numbered by the legal cells in order; a
// player with none must pass, which is their one move while the opponent can still play; and the game
// ends when neither can. The score is the disc difference at the end, the mover's discs less the
// opponent's, so a solver finds the margin perfect play wins by, empty cells counting for no one.
/// <summary>Reversi as an alternating game over bit-mask positions, scored by the final disc difference.</summary>
/// <param name="board">The board played on.</param>
public readonly struct ReversiGame(ReversiBoard board) : IAlternatingGame<BitboardPosition, int>
{
    private const int PassOnly = 1;

    /// <summary>The opening position, the first player to move.</summary>
    public BitboardPosition Start => new(board.Start.First, board.Start.Second, IsLost: false);

    /// <summary>Counts the moves: the legal cells, one pass when there are none but the opponent can play, and none at the end.</summary>
    /// <param name="state">The position.</param>
    /// <returns>How many moves the player to move has.</returns>
    public int MoveCount(BitboardPosition state)
    {
        var moves = board.Moves(state.Mover, state.Opponent);

        if (moves != 0)
        {
            return BitOperations.PopCount(moves);
        }

        return board.Moves(state.Opponent, state.Mover) != 0 ? PassOnly : 0;
    }

    /// <summary>Plays a move: a disc on the move-th legal cell, turning over what it closes off, or a pass when there is no legal cell.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move's number, from 0 below <see cref="MoveCount"/>.</param>
    /// <returns>The position after the move, from the opponent's side.</returns>
    public BitboardPosition Next(BitboardPosition state, int move)
    {
        var moves = board.Moves(state.Mover, state.Opponent);

        if (moves == 0)
        {
            return new BitboardPosition(state.Opponent, state.Mover, IsLost: false);
        }

        for (var skipped = 0; skipped < move; skipped++)
        {
            moves &= moves - 1;
        }

        var cell = BitOperations.TrailingZeroCount(moves);
        var flips = board.Flips(state.Mover, state.Opponent, cell);
        var mover = state.Mover | flips | (1UL << cell);

        return new BitboardPosition(state.Opponent & ~flips, mover, IsLost: false);
    }

    /// <summary>Nothing: Reversi is scored only at its end.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move.</param>
    /// <returns>Zero.</returns>
    public int Gain(BitboardPosition state, int move) => 0;

    /// <summary>Scores a finished position for the player to move: their discs less the opponent's.</summary>
    /// <param name="state">The finished position.</param>
    /// <returns>The disc difference.</returns>
    public int ValueWhenOver(BitboardPosition state) =>
        BitOperations.PopCount(state.Mover) - BitOperations.PopCount(state.Opponent);
}
