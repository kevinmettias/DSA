using DSAExperimentation.Domain.Mathematics.Algebra.Game;
using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

public sealed class StochasticGameTests
{
    // Matching pennies where a match of heads pays 1, of tails 3 and the rest nothing is worth 3/4. Played for ever with discount
    // 1/2 it is worth twice as much. In the second state nothing is paid, and the chance to come back is 1/3 each time, so its
    // value v is ½(⅓·1.5 + ⅔·v).
    [Fact]
    public void Solve_ARepeatedGameWithAWaitingRoom_IsTheGeometricSeries()
    {
        var game = new StochasticGame(
            [[[1, 0], [0, 3]], [[0]]],
            [[[[1, 0], [1, 0]], [[1, 0], [1, 0]]], [[[1.0 / 3, 2.0 / 3]]]],
            0.5);
        var solution = game.Solve(1e-9);

        Assert.Equal(1.5, solution.Values[0], 1e-8);
        Assert.Equal(0.375, solution.Values[1], 1e-8);
        Assert.Equal(0.75, solution.RowStrategies[0][0], 1e-6);
        Assert.Equal(0.75, solution.ColumnStrategies[0][0], 1e-6);
        Assert.Equal([1.0], solution.RowStrategies[1]);
    }

    // Against a fixed strategy the opponent decides alone, which is a Markov decision process. The best the opponent can do there
    // is the value, on either side, so both strategies are optimal and the value is right.
    [Fact]
    public void Solve_RandomGames_LeavesNeitherPlayerAnythingBetter()
    {
        var random = new Random(1953);

        for (var round = 0; round < 40; round++)
        {
            var (states, rows, columns) = (random.Next(1, 5), random.Next(1, 4), random.Next(1, 4));
            double[][][] payments = [.. Enumerable.Range(0, states).Select(_ => Table(rows, columns, () => random.Next(-5, 6)))];
            double[][][][] chances = [.. Enumerable.Range(0, states).Select(_ => Enumerable.Range(0, rows)
                .Select(_ => Enumerable.Range(0, columns).Select(_ => Law(random, states)).ToArray()).ToArray())];
            const double Discount = 0.8;
            var solution = new StochasticGame(payments, chances, Discount).Solve(1e-8);

            double[] Best(int own, double[][] fixedStrategies, Func<int, int, int, (double Payment, double[] Next)> at) => BellmanValueIteration.Solve(new MarkovDecisionProcess(
                states,
                own,
                Discount,
                [.. Enumerable.Range(0, states).Select(state => Enumerable.Range(0, own).Select(action => Enumerable.Range(0, states)
                    .Select(next => fixedStrategies[state].Select((weight, other) => weight * at(state, action, other).Next[next]).Sum()).ToArray()).ToArray())],
                [.. Enumerable.Range(0, states).Select(state => Enumerable.Range(0, own)
                    .Select(action => fixedStrategies[state].Select((weight, other) => weight * at(state, action, other).Payment).Sum()).ToArray())]));

            var most = Best(rows, solution.ColumnStrategies, (state, row, column) => (payments[state][row][column], chances[state][row][column]));
            var least = Best(columns, solution.RowStrategies, (state, column, row) => (-payments[state][row][column], chances[state][row][column]));

            Assert.All(Enumerable.Range(0, states), state =>
            {
                Assert.Equal(solution.Values[state], most[state], 1e-6);
                Assert.Equal(solution.Values[state], -least[state], 1e-6);
            });
        }
    }

    [Fact]
    public void Construction_WithoutProbabilities_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => new StochasticGame([[[1]]], [[[[0.5]]]], 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new StochasticGame([[[1]]], [[[[1]]]], 1));
    }

    private static double[][] Table(int rows, int columns, Func<double> entry) =>
        [.. Enumerable.Range(0, rows).Select(_ => Enumerable.Range(0, columns).Select(_ => entry()).ToArray())];

    private static double[] Law(Random random, int size)
    {
        double[] weights = [.. Enumerable.Range(0, size).Select(_ => random.NextDouble() + 0.01)];
        return [.. weights.Select(weight => weight / weights.Sum())];
    }
}
