using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Tests.Relations.Constraints.Linear;

public sealed class BasisPursuitTests
{
    [Fact]
    public void BasisPursuit_RecoversASparseMinimumL1Solution()
    {
        var recovered = BasisPursuit.Solve(
            [
                [1, 0, 0],
                [0, 1, 1],
            ],
            [2, 0]);

        Assert.Equal(2, recovered[0], 9);
        Assert.Equal(0, recovered[1], 9);
        Assert.Equal(0, recovered[2], 9);

        var underdetermined = BasisPursuit.Solve(
            [
                [1, 0, 1, 0],
                [0, 1, 0, 1],
            ],
            [1, 0]);
        Assert.Equal(1, underdetermined.Sum(Math.Abs), 9);
        Assert.Equal(1, underdetermined[0] + underdetermined[2], 9);
        Assert.Equal(0, underdetermined[1] + underdetermined[3], 9);
    }

    // Two measurements of five unknowns, where trying all pairs of unknowns finds the least sum too.
    [Fact]
    public void BasisPursuit_RandomSmallSystems_HasTheLeastSumOfAllPairs()
    {
        var random = new Random(41);

        for (var round = 0; round < 500; round++)
        {
            double[][] matrix = [.. Enumerable.Range(0, 2).Select(_ => Enumerable.Range(0, 5).Select(_ => (double)random.Next(-4, 5)).ToArray())];
            double[] measurements = [random.Next(-9, 10), random.Next(-9, 10)];
            var least = double.PositiveInfinity;

            for (var first = 0; first < 5; first++)
            {
                for (var second = first + 1; second < 5; second++)
                {
                    var determinant = (matrix[0][first] * matrix[1][second]) - (matrix[0][second] * matrix[1][first]);
                    var left = ((measurements[0] * matrix[1][second]) - (matrix[0][second] * measurements[1])) / determinant;
                    var right = ((matrix[0][first] * measurements[1]) - (measurements[0] * matrix[1][first])) / determinant;
                    least = determinant == 0 ? least : Math.Min(least, Math.Abs(left) + Math.Abs(right));
                }
            }

            if (double.IsFinite(least))
            {
                var solution = BasisPursuit.Solve(matrix, measurements);
                Assert.Equal(least, solution.Sum(Math.Abs), 1e-9);
                Assert.All(Enumerable.Range(0, 2), row => Assert.Equal(measurements[row], matrix[row].Zip(solution, (entry, value) => entry * value).Sum(), 1e-9));
            }
        }
    }

    // Sixty unknowns of which five are not 0, from thirty random measurements. There are about 10¹⁷ ways to choose thirty of them.
    [Fact]
    public void BasisPursuit_FewNonzeroUnknowns_AreRecovered()
    {
        var random = new Random(42);

        for (var round = 0; round < 5; round++)
        {
            double[][] matrix = [.. Enumerable.Range(0, 30).Select(_ => Enumerable.Range(0, 60).Select(_ => random.Next(2) == 0 ? 1.0 : -1.0).ToArray())];
            var sparse = new double[60];
            foreach (var place in Enumerable.Range(0, 60).OrderBy(_ => random.Next()).Take(5).ToArray())
            {
                sparse[place] = (random.NextDouble() * 20) - 10;
            }

            var recovered = BasisPursuit.Solve(matrix, [.. matrix.Select(row => row.Zip(sparse, (entry, value) => entry * value).Sum())]);
            Assert.All(sparse.Zip(recovered), pair => Assert.Equal(pair.First, pair.Second, 1e-7));
        }
    }

    // The second measurement repeats the first at another scale, which adds no constraint and must not hide the solutions.
    [Fact]
    public void BasisPursuit_RepeatedMeasurement_SolvesTheIndependentOnes()
    {
        var recovered = BasisPursuit.Solve([[1, 2, 4], [0.1, 0.2, 0.4]], [8, 0.8]);

        Assert.Equal([0, 0, 2], recovered.Select(value => Math.Round(value, 9)));
        Assert.Equal([0, 0, 0], BasisPursuit.Solve([[0, 0, 0]], [0]));
        Assert.Throws<InvalidOperationException>(() => BasisPursuit.Solve([[1, 2, 4], [0.1, 0.2, 0.4]], [8, 0.9]));
    }
}
