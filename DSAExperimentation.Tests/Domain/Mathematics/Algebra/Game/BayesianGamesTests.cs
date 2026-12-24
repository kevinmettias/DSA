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

    // Player one's type names the only action that pays (type 0 pays 1, type 1 pays 3), whatever player
    // two does, so playing one's type is strictly dominant; player two is indifferent.
    [Fact]
    public void PureEquilibrium_AcceptsAStrictlyDominantTypeContingentStrategy()
    {
        var one = Payoffs(2, 2, 2, 2, (typeOne, _, actionOne, _) => actionOne == typeOne ? 1 + (2 * typeOne) : 0);
        var two = Payoffs(2, 2, 2, 2, (_, _, _, _) => 0);
        var game = new BayesianGame([0.5, 0.5], [0.5, 0.5], one, two);

        Assert.True(game.IsPureEquilibrium([0, 1], [0, 0]));
        Assert.False(game.IsPureEquilibrium([1, 1], [0, 0]));
        Assert.False(game.IsPureEquilibrium([0, 0], [0, 0]));
    }

    // Player two is paid the index of the action chosen, so only the last action is a best reply.
    [Theory]
    [InlineData(2, 3)]
    [InlineData(3, 2)]
    public void PureEquilibrium_ChecksEveryActionOfEachPlayer(int actionsOne, int actionsTwo)
    {
        var one = Payoffs(1, 1, actionsOne, actionsTwo, (_, _, actionOne, _) => actionOne);
        var two = Payoffs(1, 1, actionsOne, actionsTwo, (_, _, _, actionTwo) => actionTwo);
        var game = new BayesianGame([1.0], [1.0], one, two);

        for (var first = 0; first < actionsOne; first++)
        {
            for (var second = 0; second < actionsTwo; second++)
            {
                Assert.Equal(
                    first == actionsOne - 1 && second == actionsTwo - 1,
                    game.IsPureEquilibrium([first], [second]));
            }
        }
    }

    private static double[][][][] Payoffs(
        int typesOne, int typesTwo, int actionsOne, int actionsTwo, Func<int, int, int, int, double> payoff) =>
        [.. Enumerable.Range(0, typesOne).Select(typeOne =>
            Enumerable.Range(0, typesTwo).Select(typeTwo =>
                Enumerable.Range(0, actionsOne).Select(actionOne =>
                    Enumerable.Range(0, actionsTwo).Select(actionTwo =>
                        payoff(typeOne, typeTwo, actionOne, actionTwo)).ToArray()).ToArray()).ToArray())];
}
