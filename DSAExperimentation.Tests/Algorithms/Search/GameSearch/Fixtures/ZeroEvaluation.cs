using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

// Takes every position at the depth limit to be even, so a depth-limited value is what the moves
// within the depth gain and force, and nothing else.
internal readonly struct ZeroEvaluation<TState> : IStaticEvaluation<TState, int>
{
    public int Evaluate(TState state) => 0;
}
