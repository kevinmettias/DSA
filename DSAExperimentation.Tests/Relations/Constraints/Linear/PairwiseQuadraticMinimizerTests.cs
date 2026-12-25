using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Tests.Relations.Constraints.Linear;

public sealed class PairwiseQuadraticMinimizerTests
{
    private static readonly double[][] UnitMatrix = [[1.0, 0.0], [0.0, 1.0]];

    // The point of the line x + 2y = 5 nearest to the origin is (1, 2).
    [Theory]
    [InlineData(double.PositiveInfinity, 1.0, 2.0)]
    [InlineData(2.0, 1.0, 2.0)]
    [InlineData(1.0, 3.0, 1.0)]
    public void NearestPointOfALine_StaysInTheBox(double mostY, double expectedX, double expectedY)
    {
        var point = PairwiseQuadraticMinimizer.Minimize(
            UnitMatrix, [0.0, 0.0], [1.0, 2.0], [double.PositiveInfinity, mostY], [5.0, 0.0]);

        Assert.Equal(expectedX, point[0], 9);
        Assert.Equal(expectedY, point[1], 9);
    }

    [Fact]
    public void AnEntryWithTheOtherSign_MovesInTheSameDirection()
    {
        // On x = y the sum (x - 3)² + (y - 1)² is least at 2.
        var point = PairwiseQuadraticMinimizer.Minimize(
            UnitMatrix, [-3.0, -1.0], [1.0, -1.0], [double.PositiveInfinity, double.PositiveInfinity], [0.0, 0.0]);

        Assert.Equal(2.0, point[0], 9);
        Assert.Equal(2.0, point[1], 9);
    }

    // On x = y the sum 0.7(x - 3)² + 0.9(y - 1)² is least at (2.1 + 0.9)/1.6. The way there from 10¹⁴ costs many digits.
    [Fact]
    public void AStartFarAway_LosesNothing()
    {
        var point = PairwiseQuadraticMinimizer.Minimize(
            [[0.7, 0.0], [0.0, 0.9]], [-2.1, -0.9], [1.0, -1.0], [double.PositiveInfinity, double.PositiveInfinity], [1e14, 1e14]);

        Assert.Equal(1.875, point[0], 1e-9);
        Assert.Equal(1.875, point[1], 1e-9);
    }

    [Fact]
    public void AFlatObjective_GoesToTheCorner()
    {
        var point = PairwiseQuadraticMinimizer.Minimize(
            [[0.0, 0.0], [0.0, 0.0]], [2.0, 1.0], [1.0, 1.0], [1.0, 0.75], [1.0, 0.0]);

        Assert.Equal([0.25, 0.75], point);
    }

    [Fact]
    public void AnObjectiveWithoutAMinimum_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => PairwiseQuadraticMinimizer.Minimize(
            [[0.0, 0.0], [0.0, 0.0]], [-1.0, -1.0], [1.0, -1.0],
            [double.PositiveInfinity, double.PositiveInfinity], [0.0, 0.0]));
    }

    // Multiplying by a power of two rounds nothing, so the unit of the objective may not change a single bit.
    [Theory]
    [InlineData(-60)]
    [InlineData(-20)]
    [InlineData(20)]
    [InlineData(60)]
    public void TheUnitOfTheObjective_ChangesNothing(int exponent)
    {
        var (random, unit) = (new Random(41), Math.ScaleB(1.0, exponent));
        for (var round = 0; round < 100; round++)
        {
            var size = random.Next(2, 8);
            var factor = Enumerable.Range(0, size).Select(_ => Enumerable.Range(0, size).Select(_ => random.NextDouble() - 0.5).ToArray()).ToArray();
            var quadratic = Enumerable.Range(0, size)
                .Select(row => Enumerable.Range(0, size).Select(column => factor.Sum(line => line[row] * line[column])).ToArray()).ToArray();
            double[] linear = [.. Enumerable.Range(0, size).Select(_ => random.NextDouble() - 0.5)];
            double[] ones = [.. Enumerable.Repeat(1.0, size)];
            double[] start = [1.0, .. Enumerable.Repeat(0.0, size - 1)];
            var point = PairwiseQuadraticMinimizer.Minimize(quadratic, linear, ones, ones, start);
            var scaled = PairwiseQuadraticMinimizer.Minimize(
                [.. quadratic.Select(row => row.Select(entry => entry * unit).ToArray())], [.. linear.Select(entry => entry * unit)], ones, ones, start);

            Assert.Equal(point, scaled);

            // At a minimum every coordinate above 0 has the least slope there is.
            var slopes = PairwiseQuadraticMinimizer.Gradient(quadratic, linear, point);
            Assert.All(point.Zip(slopes), pair => Assert.True(pair.First == 0.0 || pair.Second <= slopes.Min() + 1e-10));
        }
    }

    [Fact]
    public void NoGridPoint_IsLower()
    {
        var random = new Random(20261224);
        for (var round = 0; round < 60; round++)
        {
            // A product of a matrix with its transpose has no negative curvature; two rows of three leave a flat direction.
            var factor = Enumerable.Range(0, 2).Select(_ => Enumerable.Range(0, 3).Select(_ => (double)random.Next(-3, 4)).ToArray()).ToArray();
            var quadratic = Enumerable.Range(0, 3)
                .Select(row => Enumerable.Range(0, 3).Select(column => factor.Sum(line => line[row] * line[column])).ToArray()).ToArray();
            double[] linear = [.. Enumerable.Range(0, 3).Select(_ => (double)random.Next(-4, 5))];
            double[] normal = [.. Enumerable.Range(0, 3).Select(_ => random.Next(2) == 0 ? 1.0 : -1.0)];
            double[] start = [0.5, 0.5, 0.5];
            var point = PairwiseQuadraticMinimizer.Minimize(quadratic, linear, normal, [1.0, 1.0, 1.0], start);
            var level = normal.Sum() / 2.0;
            var least = double.PositiveInfinity;
            for (var first = 0; first <= 40; first++)
            {
                for (var second = 0; second <= 40; second++)
                {
                    var third = (level - (normal[0] * first / 40.0) - (normal[1] * second / 40.0)) / normal[2];
                    if (third is >= 0.0 and <= 1.0)
                    {
                        least = Math.Min(least, Objective([first / 40.0, second / 40.0, third]));
                    }
                }
            }

            Assert.All(point, value => Assert.InRange(value, 0.0, 1.0));
            Assert.Equal(level, normal.Zip(point, (entry, value) => entry * value).Sum(), 9);
            Assert.True(Objective(point) <= least + 1e-9, $"round {round}: {Objective(point)} against {least}");

            double Objective(double[] at) => Enumerable.Range(0, 3)
                .Sum(row => (linear[row] * at[row]) + (0.5 * at[row] * quadratic[row].Zip(at, (entry, value) => entry * value).Sum()));
        }
    }
}
