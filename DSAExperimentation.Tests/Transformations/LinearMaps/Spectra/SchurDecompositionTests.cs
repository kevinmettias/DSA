using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps.Spectra;
using static DSAExperimentation.Tests.Transformations.LinearMaps.MatrixSamples;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Spectra;

public sealed class SchurDecompositionTests
{
    [Fact]
    public void Eigenvalues_OfRossersMatrix()
    {
        var eigenvalues = SchurDecomposition.Of(Rosser).Eigenvalues;

        Assert.All(eigenvalues, value => Assert.Equal(0, value.Imaginary, 9));
        Assert.True(Distance(RosserEigenvalues, [.. eigenvalues.Select(value => value.Real).Order()]) < 1e-10);
    }

    // A cyclic shift only turns, so every shift the iteration would take by itself leaves it as it is. Its eigenvalues
    // are the roots of 1.
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(8)]
    [InlineData(11)]
    public void Eigenvalues_OfACyclicShiftAreTheRootsOfOne(int size)
    {
        var shift = Tabulate(size, size, (row, column) => row == (column + 1) % size ? 1 : 0);
        var roots = Enumerable.Range(0, size).Select(index => Complex.FromPolarCoordinates(1, 2 * Math.PI * index / size)).ToArray();

        AssertSame(roots, SchurDecomposition.Of(shift).Eigenvalues, 1e-13);
    }

    // Each word of a number of bits leads to the two that continue it, so after that many steps every word is reached from every
    // other exactly once: the matrix has the eigenvalue 2 and otherwise only 0, whose vectors hang together in chains as long as the
    // words. Chains of that length take rounding of one unit to its root of that degree.
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void Eigenvalues_OfTheGraphOfWordsAreTwoAndNothing(int length)
    {
        var count = 1 << length;
        var graph = Tabulate(count, count, (row, column) => column >> 1 == row % (count / 2) ? 1 : 0);
        var eigenvalues = SchurDecomposition.Of(graph).Eigenvalues.OrderByDescending(value => value.Magnitude).ToArray();

        Assert.True((eigenvalues[0] - 2).Magnitude < 1e-13);
        Assert.All(eigenvalues[1..], value => Assert.True(value.Magnitude < 2 * Math.Pow(count * Roundoff, 1.0 / length)));
    }

    // x⁵ - 15x⁴ + 85x³ - 225x² + 274x - 120 has the roots 1 to 5.
    [Fact]
    public void Eigenvalues_OfACompanionMatrixAreTheRootsOfItsPolynomial()
    {
        double[] coefficients = [120, -274, 225, -85, 15];
        var companion = Tabulate(5, 5, (row, column) => column == 4 ? coefficients[row] : row == column + 1 ? 1 : 0);

        AssertSame([1, 2, 3, 4, 5], SchurDecomposition.Of(companion).Eigenvalues, 1e-10);
    }

    [Theory]
    [InlineData(1, 1.0)]
    [InlineData(10, 1.0)]
    [InlineData(30, 1.0)]
    [InlineData(6, 1e-150)]
    [InlineData(6, 1e150)]
    public void Eigenvector_IsOnlyMultipliedByItsEigenvalue(int size, double unit)
    {
        var random = Random(size, size, size);
        var matrix = Tabulate(size, size, (row, column) => unit * random[row, column]);
        var spectrum = SchurDecomposition.Of(matrix);

        for (var index = 0; index < size; index++)
        {
            var vector = spectrum.Eigenvector(index);
            var left = Enumerable.Range(0, size).Max(row =>
                (Enumerable.Range(0, size).Aggregate(Complex.Zero, (sum, column) => sum + (random[row, column] * vector[column]))
                    - (spectrum.Eigenvalues[index] / unit * vector[row])).Magnitude);

            Assert.True(left <= size * size * Roundoff, $"{index}: {left}");
            Assert.Equal(1, Math.Sqrt(vector.Sum(entry => entry.Magnitude * entry.Magnitude)), 12);
        }
    }

    // The sums of the eigenvalues and of their squares are the traces of the matrix and of its square.
    [Fact]
    public void Eigenvalues_OfAComplexMatrixHaveItsTraces()
    {
        const int Size = 9;
        var (real, imaginary) = (Random(Size, Size, 1), Random(Size, Size, 2));
        var matrix = new Complex[Size, Size];

        for (var row = 0; row < Size; row++)
        {
            for (var column = 0; column < Size; column++)
            {
                matrix[row, column] = new(real[row, column], imaginary[row, column]);
            }
        }

        var trace = Enumerable.Range(0, Size).Aggregate(Complex.Zero, (sum, index) => sum + matrix[index, index]);
        var traceOfSquare = Enumerable.Range(0, Size * Size)
            .Aggregate(Complex.Zero, (sum, index) => sum + (matrix[index / Size, index % Size] * matrix[index % Size, index / Size]));
        var eigenvalues = SchurDecomposition.Of(matrix).Eigenvalues;

        Assert.True((trace - eigenvalues.Aggregate(Complex.Add)).Magnitude < 1e-12);
        Assert.True((traceOfSquare - eigenvalues.Select(value => value * value).Aggregate(Complex.Add)).Magnitude < 1e-12);
    }

    // A Jordan block has one eigenvalue and one eigenvector, which is given each time.
    [Fact]
    public void Eigenvector_OfAJordanBlockIsAlwaysTheSame()
    {
        var spectrum = SchurDecomposition.Of(Tabulate(3, 3, (row, column) => row == column ? 2 : column == row + 1 ? 1 : 0));

        Assert.All(spectrum.Eigenvalues, value => Assert.Equal(2, value));
        Assert.All(Enumerable.Range(0, 3), index => Assert.Equal(1, spectrum.Eigenvector(index)[0].Magnitude, 12));
    }

    // One divided by the gap between these two is past the largest number, so the gap has to be taken as larger than it is.
    [Fact]
    public void Eigenvector_OfEigenvaluesAlmostTheSame_IsTheirOnlyOne()
    {
        var spectrum = SchurDecomposition.Of(new[,] { { 0, 1 }, { 0, 1e-310 } });

        Assert.All(Enumerable.Range(0, 2), index => Assert.Equal(1, spectrum.Eigenvector(index)[0].Magnitude, 12));
    }

    [Fact]
    public void Of_HandlesTheSmallestCasesAndRefusesTheRest()
    {
        Assert.Empty(SchurDecomposition.Of(new double[0, 0]).Eigenvalues);
        Assert.All(SchurDecomposition.Of(new double[4, 4]).Eigenvalues, value => Assert.Equal(0, value));
        Assert.Throws<ArgumentException>(() => SchurDecomposition.Of(new double[2, 3]));
        Assert.Throws<ArgumentException>(() => SchurDecomposition.Of(new[,] { { double.NaN } }));
    }

    private static void AssertSame(Complex[] expected, IReadOnlyList<Complex> actual, double tolerance)
    {
        Assert.Equal(expected.Length, actual.Count);
        Assert.All(expected, root => Assert.Contains(actual, value => (value - root).Magnitude <= tolerance));
    }
}
