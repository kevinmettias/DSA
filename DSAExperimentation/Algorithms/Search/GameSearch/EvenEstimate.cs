using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// The estimate of a search that has none: every position the rules have not decided counts as level. A
// search with it finds what the moves within its depth force and nothing more, so a win or loss it
// reports in a game of wins and losses is proved.
/// <summary>Estimates every undecided position as level.</summary>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
/// <typeparam name="TScore">The game's score.</typeparam>
public readonly struct EvenEstimate<TState, TScore> : IStaticEvaluation<TState, TScore>
    where TScore : INumber<TScore>
{
    /// <inheritdoc/>
    public TScore Evaluate(TState state) => TScore.Zero;
}
