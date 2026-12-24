using DSAExperimentation.Domain.Games.Go;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Go;

/// <summary>Estimates a game of Go by the area each player would hold if it ended now.</summary>
/// <typeparam name="TRules">The rule set.</typeparam>
public readonly struct AreaLead<TRules> : IStaticEvaluation<GoGameState, int>
    where TRules : struct, IGoRules
{
    /// <inheritdoc/>
    public int Evaluate(GoGameState state) => default(GoPlay<TRules>).ValueWhenOver(state);
}
