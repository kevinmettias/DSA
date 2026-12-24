using DSAExperimentation.Algorithms.Search.GameSearch.MonteCarlo;
using DSAExperimentation.Domain.Games.Go;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Go;

// Random Go with one thing it must know (Brugmann, "Monte Carlo Go", 1993): a player who fills their own
// eyes kills groups that nothing else could, and playouts that do it say little. The policy picks evenly
// among the legal points that are not wholly surrounded by the mover's stones, and passes when none is
// left, which is also what ends a playout.
/// <summary>Plays Go at random but never fills a point the mover's own stones surround.</summary>
/// <typeparam name="TRules">The rule set.</typeparam>
public readonly struct KeepOwnEyes<TRules> : IPlayoutPolicy<GoGameState>
    where TRules : struct, IGoRules
{
    /// <inheritdoc/>
    public int Pick(GoGameState state, int moveCount, Random random)
    {
        // The pass is the last move; a point is kept with the chance that leaves every point seen so far
        // equally likely, so one walk over the board picks evenly.
        var picked = moveCount - 1;
        var move = 0;
        var seen = 0;

        for (var point = 0; point < state.Board.PointCount && move < moveCount - 1; point++)
        {
            if (!GoGame<TRules>.TryPlay(state, point, out _))
            {
                continue;
            }

            if (!IsOwnEye(state, point) && random.Next(++seen) == 0)
            {
                picked = move;
            }

            move++;
        }

        return picked;
    }

    private static bool IsOwnEye(GoGameState state, int point)
    {
        var side = state.Board.Side;
        var (row, column) = (point / side, point % side);

        return IsOwnOrEdge(state, row - 1, column) && IsOwnOrEdge(state, row + 1, column)
            && IsOwnOrEdge(state, row, column - 1) && IsOwnOrEdge(state, row, column + 1);
    }

    private static bool IsOwnOrEdge(GoGameState state, int row, int column)
    {
        var side = state.Board.Side;
        var isOnBoard = (uint)row < (uint)side && (uint)column < (uint)side;

        return !isOnBoard || state.Board.StoneAt((row * side) + column) == state.ToMove;
    }
}
