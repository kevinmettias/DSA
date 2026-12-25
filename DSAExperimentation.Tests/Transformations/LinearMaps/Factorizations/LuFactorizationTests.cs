using DSAExperimentation.Transformations.LinearMaps.Factorizations;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Factorizations;

public sealed class LuFactorizationTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 2)]
    [InlineData(20, 3)]
    [InlineData(60, 4)]
    public void Solve_LeavesNoMoreThanRounding(int size, int seed)
    {
        var matrix = Random(size, size, seed);
        var right = Enumerable.Range(0, size).Select(row => Math.Cos(row)).ToArray();
        var solution = new double[size];
        LuFactorization.Of(matrix).Solve(right, solution);

        Assert.True(Distance(right, Product(matrix, solution)) <= size * Roundoff * size * Math.Max(1, solution.Max(Math.Abs)));
    }

    // The condition of this one is about 1e16 and its solution is worthless, but it still solves the equations.
    [Fact]
    public void Solve_MeetsEvenEquationsItCannotSolveWell()
    {
        const int Size = 12;
        var solution = new double[Size];
        var right = Enumerable.Repeat(1.0, Size).ToArray();
        LuFactorization.Of(Hilbert(Size)).Solve(right, solution);

        Assert.True(Distance(right, Product(Hilbert(Size), solution)) <= Size * Roundoff * solution.Max(Math.Abs));
    }

    [Fact]
    public void Solve_MayWriteOverTheRightHandSide()
    {
        double[] vector = [5, 10];
        LuFactorization.Of(new double[,] { { 0, 2 }, { 5, 1 } }).Solve(vector, vector);

        Assert.Equal([1.5, 2.5], vector);
    }

    // Vandermonde's determinant is the product of the differences: 1·2·3·1·2·1 = 12 for 1, 2, 3, 4.
    [Fact]
    public void Determinant_IsThatOfTheMatrix()
    {
        Assert.Equal(12, LuFactorization.Of(Tabulate(4, 4, (row, column) => Math.Pow(row + 1, column))).Determinant, 10);
        Assert.Equal(-1, LuFactorization.Of(new double[,] { { 0, 1 }, { 1, 0 } }).Determinant);
        Assert.Equal(1, LuFactorization.Of(new double[0, 0]).Determinant);
    }

    [Fact]
    public void IsSingular_IsSeenWhenNoPivotIsLeft()
    {
        var factors = LuFactorization.Of(new double[,] { { 1, 2 }, { 2, 4 } });

        Assert.True(factors.IsSingular);
        Assert.Equal(0, factors.Determinant);
        Assert.Equal(double.PositiveInfinity, factors.EstimateCondition());
        Assert.Throws<InvalidOperationException>(() => factors.Solve([1, 1], new double[2]));
    }

    // The inverses of Hilbert's matrices are whole numbers, and with them these are exact.
    [Theory]
    [InlineData(2, 27)]
    [InlineData(3, 748)]
    [InlineData(4, 28375)]
    [InlineData(5, 943656)]
    public void EstimateCondition_IsRightForHilbertsMatrices(int size, double condition) =>
        Assert.Equal(1, LuFactorization.Of(Hilbert(size)).EstimateCondition() / condition, 8);

    [Fact]
    public void EstimateCondition_IsNeverTooLargeAndSeldomFarTooSmall()
    {
        for (var seed = 0; seed < 50; seed++)
        {
            const int Size = 8;
            var matrix = Random(Size, Size, seed);
            var factors = LuFactorization.Of(matrix);
            var inverseColumnSums = Enumerable.Range(0, Size).Select(column =>
            {
                var axis = Enumerable.Range(0, Size).Select(row => row == column ? 1.0 : 0.0).ToArray();
                factors.Solve(axis, axis);
                return axis.Sum(Math.Abs);
            });
            var columnSums = Enumerable.Range(0, Size).Select(column => Enumerable.Range(0, Size).Sum(row => Math.Abs(matrix[row, column])));
            var ratio = factors.EstimateCondition() / (inverseColumnSums.Max() * columnSums.Max());

            Assert.InRange(ratio, 1.0 / 3, 1 + 1e-12);
        }
    }

    // The first column has nothing to divide by, and the rows left over must not take its place on the diagonal.
    [Fact]
    public void Of_AMatrixWithAZeroColumn_IsSingularWithDeterminantZero()
    {
        var factors = LuFactorization.Of(new double[,] { { 0, 2, 1 }, { 0, 3, 5 }, { 0, 4, 7 } });

        Assert.True(factors.IsSingular);
        Assert.Equal(0.0, factors.Determinant);
        Assert.Throws<InvalidOperationException>(() => factors.Solve([1, 1, 1], new double[3]));
    }

    [Fact]
    public void Determinant_OfAMatrixWithANaN_IsNaN()
    {
        Assert.True(double.IsNaN(LuFactorization.Of(new[,] { { 1.0, 2.0 }, { double.NaN, 3.0 } }).Determinant));
        Assert.True(double.IsNaN(LuFactorization.Of(new[,] { { double.NaN, 2.0 }, { 0.0, 3.0 } }).Determinant));
    }

    [Fact]
    public void Of_RefusesAMatrixThatIsNotSquare() => Assert.Throws<ArgumentException>(() => LuFactorization.Of(new double[2, 3]));
}
