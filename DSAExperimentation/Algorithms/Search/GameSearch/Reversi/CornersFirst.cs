using System.Numerics;
using DSAExperimentation.Domain.Computing.Binary;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.Reversi;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Reversi;

/// <summary>Tries Reversi's corner moves first, then the moves that leave the opponent the fewest replies.</summary>
/// <param name="board">The board played on.</param>
public readonly struct CornersFirst(ReversiBoard board) : IMoveOrdering<BitboardPosition>
{
    /// <inheritdoc/>
    public void Order(BitboardPosition state, Span<int> moves)
    {
        var cells = board.Moves(state.Mover, state.Opponent);
        var corners = CornersAndMobility.CornersOf(board);
        Span<int> replies = stackalloc int[moves.Length];

        for (var move = 0; move < moves.Length; move++)
        {
            moves[move] = move;
            replies[move] = cells == 0 ? 0 : RepliesAfter(state, RankSelect.Select(cells, move), corners);
        }

        replies.Sort(moves);
    }

    // How many moves the opponent has after a disc on a cell; a corner comes before any count.
    private int RepliesAfter(BitboardPosition state, int cell, ulong corners)
    {
        var disc = 1UL << cell;

        if ((corners & disc) != 0)
        {
            return -1;
        }

        var flips = board.Flips(state.Mover, state.Opponent, cell);

        return BitOperations.PopCount(board.Moves(state.Opponent & ~flips, state.Mover | flips | disc));
    }
}
