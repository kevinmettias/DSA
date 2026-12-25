using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transitions.Games;

// A game graph's moves between its positions' numbers: where TransitionSuccessors gives the positions a position's
// moves lead to, this gives their numbers, so whatever indexes by vertex number runs over a game's positions. Each
// position is made from its number once per question, and its moves are counted once.
/// <summary>The moves of a game graph, as the edges between its positions' numbers.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TPosition">A position, with the player to move implied.</typeparam>
/// <param name="game">The game's rules, carrying the problem's input.</param>
public readonly struct NumberedMoves<TGame, TPosition>(TGame game) : ISuccessors<int, NumberedMoveChildren<TGame, TPosition>>
    where TGame : struct, IGameGraph<TPosition>
{
    /// <inheritdoc/>
    public NumberedMoveChildren<TGame, TPosition> Successors(int vertex) => new(game, game.PositionAt(vertex));
}

/// <summary>The numbers of the positions that one position's moves lead to, in move order.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TPosition">A position, with the player to move implied.</typeparam>
/// <param name="game">The game's rules.</param>
/// <param name="position">The position moved from.</param>
public readonly struct NumberedMoveChildren<TGame, TPosition>(TGame game, TPosition position) : IChildren<int>
    where TGame : struct, IGameGraph<TPosition>
{
    /// <inheritdoc/>
    public int Count { get; } = game.MoveCount(position);

    /// <inheritdoc/>
    public int Get(int index) => game.IndexOf(game.Next(position, index));
}
