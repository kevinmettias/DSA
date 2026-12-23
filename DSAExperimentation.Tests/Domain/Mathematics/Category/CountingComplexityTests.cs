using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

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
}
