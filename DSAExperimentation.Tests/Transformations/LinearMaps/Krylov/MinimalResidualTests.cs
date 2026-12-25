using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using DSAExperimentation.Transformations.LinearMaps.Krylov;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Krylov;

public sealed class MinimalResidualTests
{
    // Diffusion with a wind: the matrix is not symmetric, and conjugate gradients do not apply.
    private static double[,] Windy(int size) =>
        Tabulate(size, size, (row, column) => (column - row) switch { -1 => -1.8, 0 => 2, 1 => -0.2, _ => 0 });

    [Theory]
    [InlineData(200)]
    [InlineData(12)]
    public void Solve_MeetsEquationsThatAreNotSymmetric(int restart)
    {
        const int Size = 60;
        var right = Enumerable.Range(0, Size).Select(index => Math.Cos(index)).ToArray();
        var solution = MinimalResidual.Solve(new DenseMap(Windy(Size)), right, restart: restart);

        Assert.True(solution.HasConverged);
        Assert.True(Distance(right, Product(Windy(Size), solution.Values)) < 1e-8);
    }

    // A cyclic shift carries the one entry of the right-hand side all the way round before it is of any use, so no
    // basis shorter than the circle gains anything, and one as long solves the equations at its last step.
    [Fact]
    public void Solve_OfACyclicShiftNeedsTheWholeBasis()
    {
        const int Size = 10;
        var shift = new DenseMap(Tabulate(Size, Size, (row, column) => row == (column + 1) % Size ? 1 : 0));
        double[] right = [1, .. new double[Size - 1]];
        var whole = MinimalResidual.Solve(shift, right, restart: Size);
        var cut = MinimalResidual.Solve(shift, right, restart: Size - 1);

        Assert.True(whole.HasConverged);
        Assert.Equal(Size, whole.Steps);
        Assert.Equal(1, whole.Values[^1], 12);
        Assert.False(cut.HasConverged);
        Assert.Equal(1, cut.Residual, 12);
    }

    [Fact]
    public void Solve_WithTheMatrixItselfForAPreconditionerTakesOneStep()
    {
        var matrix = Random(15, 15, 3);
        var right = Enumerable.Repeat(1.0, 15).ToArray();
        var solution = MinimalResidual.Solve(new DenseMap(matrix), LuFactorization.Of(matrix), right);

        Assert.True(solution.HasConverged);
        Assert.Equal(1, solution.Steps);
        Assert.True(Distance(right, Product(matrix, solution.Values)) < 1e-9);
    }

    // Two equations that cannot both be met: the method ends, comes as near as can be, and says so.
    [Fact]
    public void Solve_SaysWhenThereIsNoSolution()
    {
        var solution = MinimalResidual.Solve(new DenseMap(new double[,] { { 1, 0 }, { 0, 0 } }), [3.0, 4.0]);

        Assert.False(solution.HasConverged);
        Assert.Equal(0.8, solution.Residual, 12);
        Assert.Equal(3, solution.Values[0], 12);
    }
}
