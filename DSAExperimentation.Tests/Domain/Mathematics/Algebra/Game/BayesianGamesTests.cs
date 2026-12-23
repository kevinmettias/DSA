using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

// A two-player Bayesian coordination game's pure equilibrium check.
public sealed class BayesianGamesTests
{
    [Fact]
    public void PureEquilibrium_AcceptsCoordinationAndRejectsMismatch()
    {
        // Both players want to match: 1 for matching actions, 0 otherwise, independent of types.
        double[][] matching = [[1.0, 0.0], [0.0, 1.0]];
        double[][][][] payoffs =
        [
            [matching, matching],
            [matching, matching],
        ];
        var game = new BayesianGame([0.5, 0.5], [0.5, 0.5], payoffs, payoffs);

        Assert.True(game.IsPureEquilibrium([0, 0], [0, 0]));
        Assert.True(game.IsPureEquilibrium([1, 1], [1, 1]));
        Assert.False(game.IsPureEquilibrium([0, 0], [1, 1]));
        Assert.False(game.IsPureEquilibrium([0], [0, 0]));
    }
}
