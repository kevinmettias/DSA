using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

public sealed class LinearSystemTests
{
    [Fact]
    public void ThreeEquations_HaveTheSolutionWorkedByHand()
    {
        var solution = LinearSystem.Solve(new[,] { { 2.0, 1.0, -1.0 }, { -3.0, -1.0, 2.0 }, { -2.0, 1.0, 2.0 } }, [8.0, -11.0, -3.0]);

        AssertClose([2.0, 3.0, -1.0], solution);
    }

    [Fact]
    public void AZeroOnTheDiagonal_IsNoObstacle() =>
        AssertClose([5.0, 7.0], LinearSystem.Solve(new[,] { { 0.0, 1.0 }, { 1.0, 0.0 } }, [7.0, 5.0]));

    // The same equations in very large and very small units.
    [Theory]
    [InlineData(1e-150, 1e150)]
    [InlineData(1e-20, 1.0)]
    [InlineData(1e9, 1e-9)]
    public void TheUnitOfAnEquation_ChangesNothing(double first, double second) => AssertClose(
        [2.0, 3.0],
        LinearSystem.Solve(new[,] { { 2.0 * first, first }, { second, -second } }, [7.0 * first, -second]));

    // The same unknowns in very large and very small units.
    [Theory]
    [InlineData(1e-150, 1e150)]
    [InlineData(1.0, 1e-20)]
    [InlineData(1e-20, 1.0)]
    [InlineData(1e20, 1.0)]
    public void TheUnitOfAnUnknown_ChangesNothing(double first, double second)
    {
        var solution = LinearSystem.Solve(new[,] { { 2.0 * first, second }, { first, -second } }, [7.0, -1.0]);

        Assert.NotNull(solution);
        AssertClose([2.0, 3.0], [solution[0] * first, solution[1] * second]);
    }

    // Whole numbers have an exact determinant, which says whether there is exactly one solution.
    [Fact]
    public void AnAnswerIsMissing_ExactlyWhenTheDeterminantIsZero()
    {
        var random = new Random(17);
        var singular = 0;
        for (var round = 0; round < 4_000; round++)
        {
            var size = random.Next(1, 7);
            var whole = new long[size, size];
            for (var row = 0; row < size; row++)
            {
                for (var column = 0; column < size; column++)
                {
                    whole[row, column] = random.Next(-2, 3);
                }
            }

            if (size > 2 && round % 2 == 0)
            {
                for (var column = 0; column < size; column++)
                {
                    whole[size - 1, column] = (3 * whole[0, column]) - (7 * whole[1, column]);
                }
            }

            var wanted = Enumerable.Range(0, size).Select(_ => (double)random.Next(-9, 10)).ToArray();
            var matrix = RealMatrix.Tabulate(size, size, (row, column) => whole[row, column] / 3.0);
            var right = Enumerable.Range(0, size).Select(row => wanted.Select((value, column) => matrix[row, column] * value).Sum()).ToArray();
            var solution = LinearSystem.Solve(matrix, right);

            if (Determinant(whole) == 0)
            {
                singular++;
                Assert.Null(solution);
            }
            else
            {
                AssertClose(wanted, solution);
            }
        }

        Assert.InRange(singular, 1_000, 3_500);
    }

    // A matrix that goes through fewer dimensions than it has is singular. Elimination can blow up what rounding leaves
    // of that a thousand times, and it still must not pass for a pivot. The regular matrices are of the same kind.
    [Theory]
    [InlineData(5)]
    [InlineData(100)]
    public void AMatrixThroughFewerDimensions_IsSingular(int largest)
    {
        var random = new Random(largest);
        for (var round = 0; round < 3_000; round++)
        {
            var size = random.Next(3, 15);
            var (tall, wide) = (Whole(size, size - 1), Whole(size - 1, size));
            var singular = RealMatrix.Tabulate(size, size, (row, column) =>
                Enumerable.Range(0, size - 1).Sum(inner => (double)(tall[row, inner] * wide[inner, column])));
            var other = Whole(size, size);

            Assert.Null(LinearSystem.Solve(singular, new double[size]));
            Assert.Equal(Determinant(other) == 0, LinearSystem.Solve(RealMatrix.Tabulate(size, size, (row, column) => other[row, column]), new double[size]) is null);
        }

        long[,] Whole(int rows, int columns)
        {
            var whole = new long[rows, columns];
            for (var entry = 0; entry < whole.Length; entry++)
            {
                whole[entry / columns, entry % columns] = random.Next(-largest, largest + 1);
            }

            return whole;
        }
    }

    // The inverse of the Hilbert matrix of order 4 has whole entries.
    [Fact]
    public void Inverse_OfAHilbertMatrix_HasTheWholeEntriesItShould()
    {
        double[,] expected = { { 16, -120, 240, -140 }, { -120, 1200, -2700, 1680 }, { 240, -2700, 6480, -4200 }, { -140, 1680, -4200, 2800 } };
        var hilbert = new double[4, 4];
        foreach (var index in Enumerable.Range(0, 16))
        {
            hilbert[index / 4, index % 4] = 1.0 / ((index / 4) + (index % 4) + 1);
        }

        var inverse = LinearSystem.Inverse(hilbert)!;

        Assert.All(expected.Cast<double>().Zip(inverse.Cast<double>()), pair => Assert.Equal(pair.First, pair.Second, 1e-8));
    }

    [Fact]
    public void Inverse_DependsOnNoUnit()
    {
        Assert.Null(LinearSystem.Inverse(new double[,] { { 1, 2 }, { 2, 4 } }));
        Assert.Equal(new[,] { { 1e20, 0.0 }, { 0.0, 1e-20 } }, LinearSystem.Inverse(new[,] { { 1e-20, 0.0 }, { 0.0, 1e20 } }));
        Assert.Throws<ArgumentException>(() => LinearSystem.Inverse(new double[2, 3]));
    }

    [Fact]
    public void AMissingEquation_IsRefused() =>
        Assert.Throws<ArgumentException>(() => LinearSystem.Solve(new[,] { { 1.0, 2.0 } }, [1.0, 2.0]));

    // Bareiss: every division is exact, so the last pivot is the determinant.
    private static BigInteger Determinant(long[,] matrix)
    {
        var (size, sign, previous) = (matrix.GetLength(0), 1, BigInteger.One);
        var work = new BigInteger[size, size];
        for (var entry = 0; entry < work.Length; entry++)
        {
            work[entry / size, entry % size] = matrix[entry / size, entry % size];
        }

        for (var step = 0; step < size - 1; step++)
        {
            var pivot = Enumerable.Range(step, size - step).FirstOrDefault(row => work[row, step] != 0, -1);
            if (pivot < 0)
            {
                return BigInteger.Zero;
            }

            if (pivot != step)
            {
                sign = -sign;
                for (var column = 0; column < size; column++)
                {
                    (work[step, column], work[pivot, column]) = (work[pivot, column], work[step, column]);
                }
            }

            for (var row = step + 1; row < size; row++)
            {
                for (var column = step + 1; column < size; column++)
                {
                    work[row, column] = ((work[row, column] * work[step, step]) - (work[row, step] * work[step, column])) / previous;
                }
            }

            previous = work[step, step];
        }

        return sign * work[size - 1, size - 1];
    }

    private static void AssertClose(double[] expected, double[]? actual)
    {
        Assert.NotNull(actual);
        Assert.Equal(expected.Length, actual.Length);
        Assert.All(expected.Zip(actual), pair => Assert.Equal(pair.First, pair.Second, 1e-9));
    }
}
