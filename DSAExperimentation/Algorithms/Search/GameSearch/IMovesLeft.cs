namespace DSAExperimentation.Algorithms.Search.GameSearch;

// The admissible estimate of A* for puzzles whose moves all count one: never more than the truth, and
// zero exactly at the goal, so it is the goal test too. A table of distances in a smaller puzzle, one
// that forgets some of the pieces, is always such a bound (Culberson and Schaeffer, 1998).
/// <summary>A lower bound on the moves that solve a position, zero exactly when it is solved.</summary>
/// <typeparam name="TState">A position.</typeparam>
public interface IMovesLeft<TState>
{
    /// <summary>Bounds the moves left.</summary>
    /// <param name="state">The position.</param>
    /// <returns>At most the fewest moves that solve it; 0 only when none is needed.</returns>
    int AtLeast(TState state);
}
