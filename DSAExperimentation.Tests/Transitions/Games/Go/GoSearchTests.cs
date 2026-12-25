using DSAExperimentation.Domain.Games.Go;
using DSAExperimentation.Tests.Transitions.Games.Fixtures;
using DSAExperimentation.Transitions.Games;
using DSAExperimentation.Transitions.Games.Go;
using DSAExperimentation.Transitions.Games.MonteCarlo;
using AreaGo = DSAExperimentation.Domain.Games.Go.GoPlay<DSAExperimentation.Domain.Games.Go.TrompTaylorRules>;

namespace DSAExperimentation.Tests.Transitions.Games.Go;

// Small Go solved: under area scoring and positional superko Black takes 2x2 by a point (Tromp and
// Farneback, "Combinatorics of Go") and the whole of 3x3 by opening in the middle, which the Monte Carlo
// search finds from random playouts.
public sealed partial class GoSearchTests
{
    private const int ToTheEnd = 1000;
    private const int Seed = 361;

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    public void Value_ASmallBoard_IsTheSolvedScore(int side, int score) =>
        Assert.Equal(
            score,
            AlphaBeta.Value<AreaGo, UnreachedEvaluation<GoGameState>, PassFirst, GoGameState, int>(
                default, default, default, GoGame<TrompTaylorRules>.Start(side), ToTheEnd));

    [Fact]
    public void BestMove_On3x3_OpensInTheMiddle()
    {
        var start = GoGame<TrompTaylorRules>.Start(3);
        var chosen = MonteCarloTreeSearch.BestMove<AreaGo, KeepOwnEyes<TrompTaylorRules>, AreaLead<TrompTaylorRules>, GoGameState, int>(
            default, default, default, start, new(1500, 24, 9), new Random(Seed));

        Assert.Equal(4, AreaGo.PointOf(start, chosen.Move));
    }
}
