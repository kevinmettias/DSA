namespace DSAExperimentation.Transitions.Games;

// A game graph under a move limit: a position is the graph's position with the moves still allowed, and a game that
// runs out of moves is a draw. No position can recur, since every move spends one, so the forward solvers, which a
// cycle breaks, all apply. A win here is a win that can be forced within the limit, and so is a loss; as the limit
// grows each becomes the graph's own.
/// <summary>A game graph that ends in a draw once a number of moves is spent.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TPosition">A position, with the player to move implied.</typeparam>
/// <param name="game">The game's rules, carrying the problem's input.</param>
public readonly struct ClockedGame<TGame, TPosition>(TGame game) : IAlternatingGame<(int Position, int MovesLeft), int>
    where TGame : struct, IGameGraph<TPosition>
{
    /// <inheritdoc/>
    public int MoveCount((int Position, int MovesLeft) state) =>
        state.MovesLeft == 0 ? 0 : game.MoveCount(game.PositionAt(state.Position));

    /// <inheritdoc/>
    public (int Position, int MovesLeft) Next((int Position, int MovesLeft) state, int move) =>
        (game.IndexOf(game.Next(game.PositionAt(state.Position), move)), state.MovesLeft - 1);

    /// <summary>Nothing: only the end of the game counts.</summary>
    /// <param name="state">The position moved from.</param>
    /// <param name="move">The move.</param>
    /// <returns>Zero.</returns>
    public int Gain((int Position, int MovesLeft) state, int move) => 0;

    /// <summary>What the end is worth to the player to move: 1 for a win, -1 for a loss, 0 for a draw or a spent limit.</summary>
    /// <param name="state">The position the game ended in.</param>
    /// <returns>The value.</returns>
    public int ValueWhenOver((int Position, int MovesLeft) state)
    {
        var position = game.PositionAt(state.Position);

        return game.MoveCount(position) == 0 ? (int)game.OutcomeWhenOver(position) : 0;
    }
}
