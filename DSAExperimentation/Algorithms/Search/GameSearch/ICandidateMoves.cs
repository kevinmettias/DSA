namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Which of a position's moves a search bothers with. An ordering must keep every move (IMoveOrdering);
// this may drop some, so it can change the value found, and that is its point: Gomoku's far cells
// multiply a search's work and are almost never best. A position whose game goes on keeps at least one.
/// <summary>The moves of a position that a selective search tries.</summary>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
public interface ICandidateMoves<TState>
{
    /// <summary>Counts a position's candidates.</summary>
    /// <param name="state">The position, whose game is not over.</param>
    /// <returns>How many moves to try, at least 1.</returns>
    int Count(TState state);

    /// <summary>Finds the move a candidate is.</summary>
    /// <param name="state">The position.</param>
    /// <param name="candidate">The candidate's number, from 0 below the count.</param>
    /// <returns>The move's number in the whole game; a larger candidate is a larger move.</returns>
    int MoveOf(TState state, int candidate);
}
