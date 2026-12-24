using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

// Matching pennies has the unique mixed equilibrium (1/2,1/2) and value 0; the biased zero-sum game
// [[3,1],[0,2]] has value 3/2 with maximin = minimax (U21 strong duality); strict dominance removes
// the dominated row; and Shapley values of a two-player game sum to the grand coalition value.
public sealed class NormalFormGameTests
{
    [Fact]
    public void MatchingPennies_NashEquilibrium_IsUniform()
    {
        var game = new MatrixGame(
            [[1, -1], [-1, 1]],
            [[-1, 1], [1, -1]]);

        var equilibrium = Assert.Single(NormalFormGames.ExtremeEquilibria(game));

        Assert.Equal([Half, Half], equilibrium.RowStrategy);
        Assert.Equal([Half, Half], equilibrium.ColumnStrategy);
    }

    // Von Stengel's example of a game with three rows and two columns, in Algorithmic Game Theory, chapter 3.
    [Fact]
    public void ThreeByTwoGame_HasItsThreePublishedEquilibria()
    {
        var game = new MatrixGame([[3, 3], [2, 5], [0, 6]], [[3, 2], [2, 6], [3, 1]]);
        var (third, fifth) = (new Rational(1, 3), new Rational(1, 5));
        string[] expected =
        [
            Show([1, 0, 0], [1, 0]),
            Show([4 * fifth, fifth, 0], [2 * third, third]),
            Show([0, third, 2 * third], [third, 2 * third]),
        ];

        Assert.Equal(expected.Order(), NormalFormGames.ExtremeEquilibria(game).Select(Show).Order());
    }

    // Two players who win 1 by choosing the same of n: any set of choices, each equally often, is an equilibrium.
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(3, 7)]
    [InlineData(4, 15)]
    public void CoordinationGame_HasAnEquilibriumForEverySetOfChoices(int choices, int count)
    {
        double[][] same = [.. Enumerable.Range(0, choices).Select(row =>
            Enumerable.Range(0, choices).Select(column => row == column ? 1.0 : 0.0).ToArray())];

        Assert.Equal(count, NormalFormGames.ExtremeEquilibria(new MatrixGame(same, same)).Count);
    }

    // Wilson: a game without ties has an odd number of equilibria. In each, no strategy does better than the mixture.
    [Fact]
    public void RandomGames_HaveAnOddNumberOfMutualBestReplies()
    {
        var random = new Random(77);
        for (var trial = 0; trial < 40; trial++)
        {
            var (rows, columns) = (random.Next(1, 4), random.Next(1, 5));
            double[][] Payoffs() =>
                [.. Enumerable.Range(0, rows).Select(_ => Enumerable.Range(0, columns).Select(_ => (random.Next(100_000) - 50_000) / 1024.0).ToArray())];
            var (ofRows, ofColumns) = (Payoffs(), Payoffs());
            var equilibria = NormalFormGames.ExtremeEquilibria(new MatrixGame(ofRows, ofColumns));

            Assert.Equal(1, equilibria.Count % 2);
            Assert.All(equilibria, equilibrium =>
            {
                double[] x = [.. equilibrium.RowStrategy.Select(ToDouble)];
                double[] y = [.. equilibrium.ColumnStrategy.Select(ToDouble)];
                double[] byRow = [.. ofRows.Select(row => row.Zip(y, (payoff, weight) => payoff * weight).Sum())];
                double[] byColumn = [.. y.Select((_, column) => ofColumns.Zip(x, (row, weight) => row[column] * weight).Sum())];

                Assert.Equal(byRow.Max(), byRow.Zip(x, (payoff, weight) => payoff * weight).Sum(), 1e-9);
                Assert.Equal(byColumn.Max(), byColumn.Zip(y, (payoff, weight) => payoff * weight).Sum(), 1e-9);
            });
        }
    }

    // Rock, paper and scissors, and then with rock forbidden to the second player.
    [Fact]
    public void ZeroSumEquilibria_AttainTheMinimaxValue()
    {
        double[][] wins = [[0, -1, 1], [1, 0, -1], [-1, 1, 0]];
        double[][] without = [[-1, 1], [0, -1], [1, 0]];
        var third = new Rational(1, 3);

        foreach (var payoffs in new[] { wins, without })
        {
            var game = new MatrixGame(payoffs, [.. payoffs.Select(row => row.Select(payoff => -payoff).ToArray())]);
            var value = NormalFormGames.Maximin(game);

            Assert.All(NormalFormGames.ExtremeEquilibria(game), equilibrium => Assert.Equal(value, payoffs
                .Select((row, index) => ToDouble(equilibrium.RowStrategy[index])
                    * row.Select((payoff, column) => payoff * ToDouble(equilibrium.ColumnStrategy[column])).Sum()).Sum(), 1e-9));
        }

        var fair = Assert.Single(NormalFormGames.ExtremeEquilibria(new MatrixGame(wins, [.. wins.Select(row => row.Select(payoff => -payoff).ToArray())])));
        Assert.Equal([third, third, third], fair.RowStrategy);
    }

    private static readonly Rational Half = new(1, 2);

    private static string Show(NashEquilibrium equilibrium) => Show(equilibrium.RowStrategy, equilibrium.ColumnStrategy);

    private static string Show(Rational[] row, Rational[] column) => $"{string.Join(' ', row)} | {string.Join(' ', column)}";

    private static double ToDouble(Rational value) => (double)value.Numerator / (double)value.Denominator;

    [Fact]
    public void ZeroSumGame_MaximinEqualsMinimax()
    {
        var game = new MatrixGame(
            [[3, 1], [0, 2]],
            [[-3, -1], [0, -2]]);

        Assert.Equal(1.5, NormalFormGames.Maximin(game), 9);
        Assert.Equal(1.5, NormalFormGames.Minimax(game), 9);
    }

    [Fact]
    public void MatchingPennies_HasValueZero()
    {
        var game = new MatrixGame(
            [[1, -1], [-1, 1]],
            [[-1, 1], [1, -1]]);

        Assert.Equal(0.0, NormalFormGames.Maximin(game), 9);
        Assert.Equal(0.0, NormalFormGames.Minimax(game), 9);
    }

    [Fact]
    public void DominatedRow_IsEliminated()
    {
        var game = new MatrixGame(
            [[0, 0], [3, 1]],
            [[0, 0], [3, 1]]);

        Assert.Equal([1], NormalFormGames.IteratedRowElimination(game));
    }

    [Fact]
    public void ShapleyValue_TwoPlayerGame_MatchesMarginalContributions()
    {
        double[] value = [0, 1, 2, 4];
        var shapley = NormalFormGames.ShapleyValue(value, 2);

        Assert.Equal(1.5, shapley[0], 12);
        Assert.Equal(2.5, shapley[1], 12);
    }

    // Gibbons, Game Theory for Applied Economists, figure 1.1.1: Right is dominated by Middle, then Down
    // by Up, then Left by Middle, so only Up survives. No row is dominated in the first round.
    [Fact]
    public void IteratedElimination_UsesTheRoundsThatRemoveColumns()
    {
        var game = new MatrixGame(
            [[1, 1, 0], [0, 0, 2]],
            [[0, 2, 1], [3, 1, 0]]);

        Assert.Equal([0], NormalFormGames.IteratedRowElimination(game));
    }

    // The first row ties with the second in one column, so it is only weakly dominated and survives.
    [Fact]
    public void IteratedElimination_KeepsAWeaklyDominatedRow()
    {
        var game = new MatrixGame(
            [[1, 0], [1, 1]],
            [[0, 0], [0, 0]]);

        Assert.Equal([0, 1], NormalFormGames.IteratedRowElimination(game));
    }
}
