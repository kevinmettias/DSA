using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Factorizations;

public sealed class CholeskyFactorizationTests
{
    // The symmetric Pascal matrix is the product of the triangle of binomials with its transpose (Vandermonde's
    // identity), so the factor is Pascal's triangle itself.
    [Fact]
    public void Lower_OfPascalsMatrixIsPascalsTriangle()
    {
        const int Size = 8;
        var triangle = new double[Size, Size];

        for (var row = 0; row < Size; row++)
        {
            triangle[row, 0] = 1;

            for (var column = 1; column <= row; column++)
            {
                triangle[row, column] = triangle[row - 1, column - 1] + triangle[row - 1, column];
            }
        }

        Assert.True(CholeskyFactorization.TryFactor(Product(triangle, Transposed(triangle)), out var factorization));
        Assert.True(Distance(triangle, factorization.Lower()) < 1e-9);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(15)]
    [InlineData(40)]
    public void Solve_LeavesNoMoreThanRounding(int size)
    {
        var tall = Random(size + 5, size, size);
        var matrix = Product(Transposed(tall), tall);
        var right = Enumerable.Range(0, size).Select(row => Math.Sin(row + 1)).ToArray();
        var solution = new double[size];

        Assert.True(CholeskyFactorization.TryFactor(matrix, out var factorization));
        factorization.Solve(right, solution);
        Assert.True(Distance(right, Product(matrix, solution)) <= size * Roundoff * Largest(matrix) * size * solution.Max(Math.Abs));
    }

    [Fact]
    public void TryFactor_IsTheTestForAPositiveDefiniteMatrix()
    {
        Assert.False(CholeskyFactorization.TryFactor(new double[,] { { 1, 2 }, { 2, 1 } }, out var none));
        Assert.Null(none);
        Assert.False(CholeskyFactorization.TryFactor(new double[,] { { 1, 1 }, { 1, 1 } }, out _));
        Assert.False(CholeskyFactorization.TryFactor(new[,] { { double.NaN } }, out _));
        Assert.True(CholeskyFactorization.TryFactor(Hilbert(8), out _));
    }
}
