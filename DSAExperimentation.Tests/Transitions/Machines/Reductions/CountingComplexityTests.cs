using DSAExperimentation.Transitions.Machines.Reductions;

namespace DSAExperimentation.Tests.Transitions.Machines.Reductions;

public sealed class CountingComplexityTests
{
    [Fact]
    public void CountCnfSolutions_MatchesBruteForceSharpSat()
    {
        Assert.Equal(3, CountingComplexity.CountCnfSolutions(2, [[1, 2]]));
        Assert.Equal(1, CountingComplexity.CountCnfSolutions(2, [[1], [2]]));
        Assert.Equal(0, CountingComplexity.CountCnfSolutions(2, [[1], [-1]]));
    }

    [Fact]
    public void PermanentAndDeterminant_DifferAndMatchKnownMatrices()
    {
        int[][] matrix =
        [
            [1, 2, 3],
            [4, 5, 6],
            [7, 8, 9],
        ];

        Assert.Equal(0, CountingComplexity.Determinant(matrix));
        Assert.Equal(450, CountingComplexity.Permanent(matrix));
        Assert.Equal(2, CountingComplexity.Permanent([[1, 1], [1, 1]]));
        Assert.Equal(0, CountingComplexity.Determinant([[1, 1], [1, 1]]));
    }

    // 50^8 and 300^5 fit a long, though the minors multiplied on the way to them do not.
    [Fact]
    public void Determinant_OfADiagonalMatrix_IsTheProductOfTheDiagonal()
    {
        Assert.Equal(39_062_500_000_000, CountingComplexity.Determinant(Diagonal(8, 50)));
        Assert.Equal(2_430_000_000_000, CountingComplexity.Determinant(Diagonal(5, 300)));
    }

    // Cofactor expansion in exact integers is the definition; Bareiss has to agree with it on every matrix.
    [Fact]
    public void Determinant_OfRandomMatrices_MatchesTheCofactorExpansion()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 60; round++)
        {
            var size = random.Next(1, 8);
            var matrix = Enumerable.Range(0, size)
                .Select(_ => Enumerable.Range(0, size).Select(_ => random.Next(-99, 100)).ToArray()).ToArray();

            Assert.Equal(Cofactors(matrix), CountingComplexity.Determinant(matrix));
        }
    }

    // Every entry 99 gives 8! * 99^8, which is past a long: refused rather than wrapped.
    [Fact]
    public void Permanent_PastTheLargestLong_IsRefused()
    {
        var matrix = Enumerable.Range(0, 8).Select(_ => Enumerable.Repeat(99, 8).ToArray()).ToArray();

        Assert.Throws<OverflowException>(() => CountingComplexity.Permanent(matrix));
    }

    private static int[][] Diagonal(int size, int value) =>
        [.. Enumerable.Range(0, size).Select(row => Enumerable.Range(0, size).Select(column => row == column ? value : 0).ToArray())];

    private static System.Numerics.BigInteger Cofactors(int[][] matrix)
    {
        if (matrix.Length == 1)
        {
            return matrix[0][0];
        }

        var total = System.Numerics.BigInteger.Zero;

        for (var column = 0; column < matrix.Length; column++)
        {
            var minor = matrix.Skip(1).Select(row => row.Where((_, index) => index != column).ToArray()).ToArray();
            total += (column % 2 == 0 ? 1 : -1) * matrix[0][column] * Cofactors(minor);
        }

        return total;
    }
}
