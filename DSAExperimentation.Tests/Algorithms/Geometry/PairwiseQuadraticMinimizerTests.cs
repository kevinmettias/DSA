using DSAExperimentation.Algorithms.Geometry;

namespace DSAExperimentation.Tests.Algorithms.Geometry;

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
