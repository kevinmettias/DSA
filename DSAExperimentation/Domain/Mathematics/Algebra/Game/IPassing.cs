namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

// The position with the turn handed over and nothing played. It need not be a move of the game - Gomoku
// has no pass - but a search may ask what the player who just moved would do if left alone, which is
// what a threat is.
/// <summary>Positions whose turn can be handed to the other player with nothing played.</summary>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
public interface IPassing<TState>
{
    /// <summary>Hands the turn over.</summary>
    /// <param name="state">A position whose game is not over.</param>
    /// <returns>The same position with the other player to move.</returns>
    TState Pass(TState state);
}
