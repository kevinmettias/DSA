using DSAExperimentation.Transformations.LinearMaps.Spectra;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Spectra;

public sealed class SymmetricEigenbasisTests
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
        var spectrum = SymmetricEigenbasis.Of(matrix).Values;

        Assert.All(spectrum.SkipLast(1), value => Assert.Equal(3, value / scale, 12));
        Assert.Equal(27, spectrum[^1] / scale, 12);
    }

    // The path on n vertices with -1 beside a diagonal of 2 has eigenvalues 2 - 2 cos(k pi / (n+1)).
    [Fact]
    public void Of_MatchesTheClosedFormOfATridiagonalMatrix()
    {
        const int Size = 40;
        var spectrum = SymmetricEigenbasis.Of(SecondDifference(Size)).Values;

        for (var index = 0; index < Size; index++)
        {
            Assert.Equal(2 - (2 * Math.Cos((index + 1) * Math.PI / (Size + 1))), spectrum[index], 12);
        }
    }

    [Fact]
    public void Of_FindsTheEigenvaluesOfRossersMatrix()
    {
        var spectrum = SymmetricEigenbasis.Of(Rosser).Values;

        Assert.True(Distance(RosserEigenvalues, spectrum) < 1e-11);
    }

    // Each axis is only stretched, and the axes stand at right angles, also where eigenvalues are equal.
    [Fact]
    public void Axes_AreOrthonormalAndOnlyStretched()
    {
        var square = Random(12, 12, 7);

        foreach (var matrix in new[] { Rosser, Tabulate(12, 12, (row, column) => square[row, column] + square[column, row]) })
        {
            var basis = SymmetricEigenbasis.Of(matrix);

            AssertOrthonormalColumns(basis.Axes);

            for (var index = 0; index < basis.Values.Count; index++)
            {
                var axis = basis.Axis(index);

                Assert.True(Distance([.. axis.Select(entry => basis.Values[index] * entry)], Product(matrix, axis)) <= 12 * Roundoff * Largest(matrix));
            }
        }
    }

    [Fact]
    public void Of_LeavesItsArgumentAloneAndHandlesTheSmallestCases()
    {
        double[][] matrix = [[0, 1], [1, 0]];

        Assert.Equal([-1.0, 1.0], SymmetricEigenbasis.Of(matrix).Values.Select(value => Math.Round(value, 12)));
        Assert.Equal([0.0, 1.0], matrix[0]);
        Assert.Equal([0.0, 0.0], SymmetricEigenbasis.Of([[0, 0], [0, 0]]).Values);
        Assert.Empty(SymmetricEigenbasis.Of([]).Values);
    }

    [Fact]
    public void Of_RefusesAMatrixThatIsNotRealSymmetric()
    {
        Assert.Throws<ArgumentException>(() => SymmetricEigenbasis.Of([[1, 2], [3, 1]]));
        Assert.Throws<ArgumentException>(() => SymmetricEigenbasis.Of([[1, 2]]));
        Assert.Throws<ArgumentException>(() => SymmetricEigenbasis.Of([[double.NaN]]));
    }
}
