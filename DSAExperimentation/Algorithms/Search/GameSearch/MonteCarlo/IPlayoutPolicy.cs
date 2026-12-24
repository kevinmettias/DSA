namespace DSAExperimentation.Algorithms.Search.GameSearch.MonteCarlo;

// How a playout picks its moves. Picking evenly is the least a policy can do and already makes the
// search converge; one that avoids a game's pointless moves (UniformPlayout's counterpart for Go never
// fills its own eyes) makes each playout say more. The chance comes from the caller's Random, so a
// seeded search repeats itself.
/// <summary>The choice of each move in a playout.</summary>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
public interface IPlayoutPolicy<TState>
{
    /// <summary>Picks a move.</summary>
    /// <param name="state">The position, whose game is not over.</param>
    /// <param name="moveCount">How many moves the position has, at least 1.</param>
    /// <param name="random">Where the policy's chance comes from.</param>
    /// <returns>A move's number, from 0 below <paramref name="moveCount"/>.</returns>
    int Pick(TState state, int moveCount, Random random);
}
