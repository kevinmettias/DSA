using DSAExperimentation.Domain.Mathematics.Algebra.Game;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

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

    // Player one wants to meet player two, who wants to meet in one half of the cases and to avoid in the other. Both know this,
    // but only player two knows the case (Osborne, An Introduction to Game Theory, example 273.1). The one equilibrium without
    // mixing is that one goes to B and two goes to B when wanting to meet and to S when not.
    [Fact]
    public void Equilibria_MeetingOrAvoiding_AreTheOnesOfOsborne()
    {
        double[][] one = [[2, 0], [0, 1]];
        var game = new BayesianGame([1.0], [0.5, 0.5], [[one, one]], [[[[1, 0], [0, 2]], [[0, 2], [1, 0]]]]);
        var (first, second) = Assert.Single(game.PureEquilibria());

        Assert.Equal([0], first);
        Assert.Equal([0, 1], second);

        // Two is only willing to mix when wanting to meet if one goes to B with chance 2/3, and when wanting to avoid if with 1/3.
        var mixed = NormalFormGames.ExtremeEquilibria(game.ToNormalForm());
        Assert.Equal([1.0 / 3, 2.0 / 3, 1], mixed.Select(equilibrium => ToDouble(equilibrium.RowStrategy[0])).Distinct().Order());
    }

    // Each equilibrium of the game of plans gives every type a chance for each action, and no type can then do better.
    [Fact]
    public void ToNormalForm_RandomGames_HasTheEquilibriaOfTheTypes()
    {
        var random = new Random(1967);
        var mixtures = 0;

        for (var round = 0; round < 60; round++)
        {
            var (typesOne, typesTwo) = (random.Next(1, 3), random.Next(1, 3));
            var one = Payoffs(typesOne, typesTwo, 2, 2, (_, _, _, _) => random.Next(-4, 5));
            var two = Payoffs(typesOne, typesTwo, 2, 2, (_, _, _, _) => random.Next(-4, 5));
            double[] Priors(int types) => types == 1 ? [1.0] : [0.25, 0.75];
            var game = new BayesianGame(Priors(typesOne), Priors(typesTwo), one, two);
            var normal = game.ToNormalForm();
            var pure = Enumerable.Range(0, normal.RowCount * normal.ColumnCount).Count(pair =>
            {
                var (row, column) = (pair / normal.ColumnCount, pair % normal.ColumnCount);
                return Enumerable.Range(0, normal.RowCount).All(other => normal.RowPayoff(other, column) <= normal.RowPayoff(row, column) + 1e-12)
                    && Enumerable.Range(0, normal.ColumnCount).All(other => normal.ColumnPayoff(row, other) <= normal.ColumnPayoff(row, column) + 1e-12);
            });
            Assert.Equal(pure, game.PureEquilibria().Count);

            foreach (var equilibrium in NormalFormGames.ExtremeEquilibria(normal))
            {
                double[] Plays(IEnumerable<double> plans, int types) => [.. Enumerable.Range(0, types)
                    .Select(type => plans.Where((_, plan) => ((plan >> (types - 1 - type)) & 1) == 0).Sum())];
                var (first, second) = (Plays(equilibrium.RowStrategy.Select(ToDouble), typesOne), Plays(equilibrium.ColumnStrategy.Select(ToDouble), typesTwo));
                mixtures += first.Any(share => share is > 0 and < 1) ? 1 : 0;

                AssertBest(first, Priors(typesTwo), second, (own, other, action, reply) => one[own][other][action][reply]);
                AssertBest(second, Priors(typesOne), first, (own, other, action, reply) => two[other][own][reply][action]);
            }
        }

        Assert.True(mixtures > 20, $"{mixtures}");

        // The shares are those of action 0; action 1 has the rest.
        static void AssertBest(double[] own, double[] priors, double[] others, Func<int, int, int, int, double> payoff) => Assert.All(Enumerable.Range(0, own.Length), type =>
        {
            double Mean(int action) => priors.Select((prior, other) =>
                prior * ((others[other] * payoff(type, other, action, 0)) + ((1 - others[other]) * payoff(type, other, action, 1)))).Sum();
            Assert.Equal(Math.Max(Mean(0), Mean(1)), (own[type] * Mean(0)) + ((1 - own[type]) * Mean(1)), 1e-9);
        });
    }

    private static double ToDouble(Rational value) => (double)value.Numerator / (double)value.Denominator;

    private static double[][][][] Payoffs(
        int typesOne, int typesTwo, int actionsOne, int actionsTwo, Func<int, int, int, int, double> payoff) =>
        [.. Enumerable.Range(0, typesOne).Select(typeOne =>
            Enumerable.Range(0, typesTwo).Select(typeTwo =>
                Enumerable.Range(0, actionsOne).Select(actionOne =>
                    Enumerable.Range(0, actionsTwo).Select(actionTwo =>
                        payoff(typeOne, typeTwo, actionOne, actionTwo)).ToArray()).ToArray()).ToArray())];

    // A sealed bid of 0, 1 or 2 for something worth 0, 1 or 2 to each bidder, all as likely; the higher bid wins and pays itself,
    // and a tie is broken by lot. For every equilibrium the truth is one of the revealing game and gives the same. The plans in
    // which everyone bids the whole worth are none, and there a bidder would rather name a lower one.
    [Fact]
    public void Revealing_AnEquilibrium_MakesTheTruthOne()
    {
        const int Types = 3;
        double[] even = [1.0 / 3, 1.0 / 3, 1.0 / 3];
        int[] truth = [0, 1, 2];
        var auction = new BayesianGame(
            even,
            even,
            Tables((one, _, bid, other) => bid > other ? one - bid : bid == other ? (one - bid) / 2.0 : 0),
            Tables((_, two, other, bid) => bid > other ? two - bid : bid == other ? (two - bid) / 2.0 : 0));
        var equilibria = auction.PureEquilibria();

        Assert.NotEmpty(equilibria);
        Assert.All(equilibria, plans =>
        {
            var revealing = auction.Revealing(plans.PlayerOne, plans.PlayerTwo);

            Assert.True(revealing.IsPureEquilibrium(truth, truth));
            Assert.Equal(auction.ExpectedPayoffs(plans.PlayerOne, plans.PlayerTwo), revealing.ExpectedPayoffs(truth, truth));
        });
        Assert.False(auction.IsPureEquilibrium(truth, truth));
        Assert.False(auction.Revealing(truth, truth).IsPureEquilibrium(truth, truth));

        static double[][][][] Tables(Func<int, int, int, int, double> payoff) =>
        [
            .. Enumerable.Range(0, Types).Select(one => Enumerable.Range(0, Types).Select(two => Enumerable.Range(0, Types)
                .Select(first => Enumerable.Range(0, Types).Select(second => payoff(one, two, first, second)).ToArray()).ToArray()).ToArray()),
        ];
    }

    [Fact]
    public void Revealing_InRandomGames_MakesTheTruthAnEquilibriumForEveryEquilibrium()
    {
        var random = new Random(20261224);
        var found = 0;

        for (var round = 0; round < 60; round++)
        {
            var game = new BayesianGame([0.3, 0.7], [0.6, 0.4], Payoffs(), Payoffs());

            foreach (var (one, two) in game.PureEquilibria())
            {
                var revealing = game.Revealing(one, two);
                found++;

                Assert.True(revealing.IsPureEquilibrium([0, 1], [0, 1]));
                Assert.Equal(game.ExpectedPayoffs(one, two), revealing.ExpectedPayoffs([0, 1], [0, 1]));
            }
        }

        Assert.True(found > 20);

        double[][][][] Payoffs() =>
        [
            .. Enumerable.Range(0, 2).Select(_ => Enumerable.Range(0, 2).Select(_ => Enumerable.Range(0, 3)
                .Select(_ => Enumerable.Range(0, 3).Select(_ => (double)random.Next(10)).ToArray()).ToArray()).ToArray()),
        ];
    }
}
