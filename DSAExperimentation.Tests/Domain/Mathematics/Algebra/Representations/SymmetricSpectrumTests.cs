using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SymmetricSpectrumTests
{
    // aI + b(J - I) on n points has eigenvalues a + (n-1)b once and a - b repeated n - 1 times.
    [Theory]
    [InlineData(1e-150)]
    [InlineData(1.0)]
    [InlineData(1e150)]
    public void Of_KeepsRepeatedEigenvaluesAccurateAtEveryScale(double scale)
    {
        const int Size = 12;
        var matrix = Enumerable.Range(0, Size)
            .Select(row => Enumerable.Range(0, Size).Select(column => scale * (row == column ? 5 : 2)).ToArray())
            .ToArray();
        var spectrum = SymmetricSpectrum.Of(matrix);

        Assert.All(spectrum[..^1], value => Assert.Equal(3, value / scale, 12));
        Assert.Equal(27, spectrum[^1] / scale, 12);
    }

    // The path on n vertices with -1 beside a diagonal of 2 has eigenvalues 2 - 2 cos(k pi / (n+1)).
    [Fact]
    public void Of_MatchesTheClosedFormOfATridiagonalMatrix()
    {
        const int Size = 40;
        var matrix = Enumerable.Range(0, Size)
            .Select(row => Enumerable.Range(0, Size)
                .Select(column => Math.Abs(row - column) switch { 0 => 2.0, 1 => -1.0, _ => 0.0 }).ToArray())
            .ToArray();
        var spectrum = SymmetricSpectrum.Of(matrix);

        for (var index = 0; index < Size; index++)
        {
            Assert.Equal(2 - (2 * Math.Cos((index + 1) * Math.PI / (Size + 1))), spectrum[index], 12);
        }
    }

    [Fact]
    public void Of_LeavesItsArgumentAloneAndHandlesTheSmallestCases()
    {
        double[][] matrix = [[0, 1], [1, 0]];

        Assert.Equal([-1.0, 1.0], SymmetricSpectrum.Of(matrix).Select(value => Math.Round(value, 12)));
        Assert.Equal([0.0, 1.0], matrix[0]);
        Assert.Equal([0.0, 0.0], SymmetricSpectrum.Of([[0, 0], [0, 0]]));
        Assert.Empty(SymmetricSpectrum.Of([]));
    }

    [Fact]
    public void Of_RefusesAMatrixThatIsNotRealSymmetric()
    {
        Assert.Throws<ArgumentException>(() => SymmetricSpectrum.Of([[1, 2], [3, 1]]));
        Assert.Throws<ArgumentException>(() => SymmetricSpectrum.Of([[1, 2]]));
        Assert.Throws<ArgumentException>(() => SymmetricSpectrum.Of([[double.NaN]]));
    }
}
