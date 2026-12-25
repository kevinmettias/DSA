using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Factorizations;

public sealed class TridiagonalFactorizationTests
{
    // A string under an even load hangs in a parabola: i(n + 1 - i)/2 at point i.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(100)]
    public void Solve_FindsTheParabolaOfAnEvenLoad(int size)
    {
        double[] beside = [.. Enumerable.Repeat(-1.0, size - 1)];
        var factorization = new TridiagonalFactorization(beside, [.. Enumerable.Repeat(2.0, size)], beside);
        var solution = Enumerable.Repeat(1.0, size).ToArray();
        factorization.Solve(solution, solution);

        Assert.All(solution.Select((value, index) => value / ((index + 1) * (size - index) / 2.0)), ratio => Assert.Equal(1, ratio, 11));
    }

    [Fact]
    public void Solve_AgreesWithTheWholeMatrix()
    {
        double[] lower = [1, -2, 3];
        double[] diagonal = [4, 5, -7, 6];
        double[] upper = [2, 1, -3];
        var matrix = Tabulate(4, 4, (row, column) => (column - row) switch { -1 => lower[column], 0 => diagonal[row], 1 => upper[row], _ => 0 });
        double[] right = [1, 2, 3, 4];
        var solution = new double[4];
        new TridiagonalFactorization(lower, diagonal, upper).Solve(right, solution);

        Assert.True(Distance(right, Product(matrix, solution)) < 1e-13);
    }

    [Fact]
    public void Constructor_RefusesWhatItCannotFactor()
    {
        Assert.Throws<ArgumentException>(() => new TridiagonalFactorization([1], [0, 1], [1]));
        Assert.Throws<ArgumentException>(() => new TridiagonalFactorization([1], [1, 1], [1]));
        Assert.Throws<ArgumentException>(() => new TridiagonalFactorization([], [1, 1], []));
        Assert.Throws<ArgumentException>(() => new TridiagonalFactorization([], [], []));
    }
}
