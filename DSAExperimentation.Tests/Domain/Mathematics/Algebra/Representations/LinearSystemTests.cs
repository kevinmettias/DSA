using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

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

    [Fact]
    public void AMissingEquation_IsRefused() =>
        Assert.Throws<ArgumentException>(() => LinearSystem.Solve(new[,] { { 1.0, 2.0 } }, [1.0, 2.0]));

    // Bareiss: every division is exact, so the last pivot is the determinant.
    private static long Determinant(long[,] matrix)
    {
        var work = (long[,])matrix.Clone();
        var (size, sign, previous) = (work.GetLength(0), 1L, 1L);
        for (var step = 0; step < size - 1; step++)
        {
            var pivot = Enumerable.Range(step, size - step).FirstOrDefault(row => work[row, step] != 0, -1);
            if (pivot < 0)
            {
                return 0;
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
