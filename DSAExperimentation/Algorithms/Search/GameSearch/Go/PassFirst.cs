using DSAExperimentation.Domain.Games.Go;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Go;

// Two passes end a game of Go, so trying the pass first gives alpha-beta a score to cut against after two
// plies, where the points in order lead it down lines as long as the ko rule allows. The points follow
// in their own order.
/// <summary>Tries Go's pass before any point.</summary>
public readonly struct PassFirst : IMoveOrdering<GoGameState>
{
    /// <inheritdoc/>
    public void Order(GoGameState state, Span<int> moves)
    {
        // The pass is the last move by number.
        moves[0] = moves.Length - 1;

        for (var move = 1; move < moves.Length; move++)
        {
            moves[move] = move - 1;
        }
    }
}
