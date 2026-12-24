using System.Numerics;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.Reversi;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Reversi;

// What matters in Reversi before the end (Rosenbloom, "A world-championship-level Othello program",
// 1982): not the discs held, which the last moves turn over by the dozen, but the moves each player has,
// since a player short of them must give something up, and the corners, which can never be turned. The
// estimate is in discs, the game's own score, and is kept inside the most a game can be won by.
/// <summary>Estimates a Reversi position by the corners held and the moves open to each player.</summary>
/// <param name="board">The board played on.</param>
public readonly struct CornersAndMobility(ReversiBoard board) : IStaticEvaluation<BitboardPosition, int>
{
    private const int CornerWeight = 10;

    /// <inheritdoc/>
    public int Evaluate(BitboardPosition state)
    {
        var corners = CornersOf(board);
        var cornerLead = BitOperations.PopCount(state.Mover & corners) - BitOperations.PopCount(state.Opponent & corners);
        var mobilityLead = BitOperations.PopCount(board.Moves(state.Mover, state.Opponent))
            - BitOperations.PopCount(board.Moves(state.Opponent, state.Mover));
        var most = board.CellCount - 1;

        return Math.Clamp((CornerWeight * cornerLead) + mobilityLead, -most, most);
    }

    // The four corner cells, numbered row by row.
    internal static ulong CornersOf(ReversiBoard board)
    {
        var last = board.Side - 1;
        var lowRow = 1UL | (1UL << last);

        return lowRow | (lowRow << (last * board.Side));
    }
}
