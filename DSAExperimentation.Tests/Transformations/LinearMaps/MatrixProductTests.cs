using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Tests.Transformations.LinearMaps;

public sealed class MatrixProductTests
{
    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(3, 4, 2)]
    [InlineData(5, 1, 5)]
    [InlineData(1, 6, 1)]
    public void Of_IsTheDefinitionInEveryShape(int rows, int inner, int columns)
    {
        var (left, right) = (MatrixSamples.Random(rows, inner, 1), MatrixSamples.Random(inner, columns, 2));
        var expected = MatrixSamples.Product(left, right);
        var product = MatrixProduct.Of<FloatingPlusTimes<double>, double>(left, right);
        var jagged = MatrixProduct.Of<FloatingPlusTimes<double>, double>(Rows(left), Rows(right));
        var strided = MatrixProduct.Of<FloatingPlusTimes<double>, double>(Strided(left), Strided(right));

        Assert.True(MatrixSamples.Distance(expected, product) <= inner * MatrixSamples.Roundoff);
        Assert.Equal(Rows(product), jagged);
        Assert.Equal(product.Cast<double>(), strided);
    }

    // The entries of matrices need not commute, so in every entry the left factor's must stay on the left.
    [Fact]
    public void Of_KeepsTheOrderOfTheFactors()
    {
        int[] shear = [1, 1, 0, 1];
        int[] swap = [0, 1, 1, 0];

        Assert.Equal(
            [[[1, 1, 1, 0]]],
            MatrixProduct.Of<RingSemiring<MatrixRing<int, CheckedInteger<int>, Two>, int[]>, int[]>([[shear]], [[swap]]));
        Assert.Equal(
            [[[0, 1, 1, 1]]],
            MatrixProduct.Of<RingSemiring<MatrixRing<int, CheckedInteger<int>, Two>, int[]>, int[]>([[swap]], [[shear]]));
    }

    // Every way from two sources to three targets leads through a space with nothing in it, so there is none: 0 over
    // numbers, and unreachable over lengths. An answer without entries, or one never written, would be wrong here.
    [Fact]
    public void Of_ThroughAnEmptySpace_IsTheMatrixOfNoWays()
    {
        Assert.Equal(new long[2, 3], MatrixProduct.Of<PlusTimes<long>, long>(new long[2, 0], new long[0, 3]));
        Assert.Equal(
            Enumerable.Repeat(MinPlus<long>.Zero, 6),
            MatrixProduct.Of<MinPlus<long>, long>(new StridedWeights<long>([], 2, 0), new StridedWeights<long>([], 0, 3)));
        Assert.Equal(new long[2, 0], MatrixProduct.Of<PlusTimes<long>, long>(new long[2, 3], new long[3, 0]));
        Assert.Equal(new long[0, 3], MatrixProduct.Of<PlusTimes<long>, long>(new long[0, 2], new long[2, 3]));
    }

    [Fact]
    public void Of_FactorsThatDoNotFit_AreRefused()
    {
        Assert.Throws<ArgumentException>(() => MatrixProduct.Of<PlusTimes<long>, long>(new long[2, 3], new long[2, 3]));
        Assert.Throws<ArgumentException>(() => MatrixProduct.Of<PlusTimes<long>, long>([[1, 2, 3]], [[1], [2]]));
        Assert.Throws<ArgumentException>(() => MatrixProduct.Of<PlusTimes<long>, long>([[1, 2], [3]], [[1], [2]]));
        Assert.Throws<ArgumentException>(() => MatrixProduct.Of<PlusTimes<long>, long>([[1, 2]], [[1], [2, 3]]));
        Assert.Throws<ArgumentException>(() =>
            MatrixProduct.Of<PlusTimes<long>, long>(new StridedWeights<long>([1, 2], 1, 2), new StridedWeights<long>([1, 2, 3], 3, 1)));
    }

    // The real form of a product is the product of the real forms, which are products of real numbers only.
    [Fact]
    public void ComplexProducts_AgreeWithTheirRealForm()
    {
        var (left, right) = (RandomComplex(3, 4, 5), RandomComplex(4, 2, 6));
        var product = MatrixProduct.Of<Complex, Complex>(left, right);

        Assert.True(MatrixSamples.Distance(MatrixSamples.Product(Real(left), Real(right)), Real(product)) <= 8 * MatrixSamples.Roundoff);
    }

    private static Complex[,] RandomComplex(int rows, int columns, int seed)
    {
        var random = new Random(seed);
        var matrix = new Complex[rows, columns];

        for (var row = 0; row < rows; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                matrix[row, column] = new((2 * random.NextDouble()) - 1, (2 * random.NextDouble()) - 1);
            }
        }

        return matrix;
    }

    private static double[,] Real(Complex[,] matrix) =>
        WrittenWeights.AsTable<double, RealForm<ArrayWeights<Complex>>>(new(new(matrix)));

    private static double[][] Rows(double[,] matrix) => [.. matrix.Cast<double>().Chunk(matrix.GetLength(1))];

    private static StridedWeights<double> Strided(double[,] matrix) =>
        new([.. matrix.Cast<double>()], matrix.GetLength(0), matrix.GetLength(1));

    private readonly struct Two : IMatrixSize
    {
        public static int Size => 2;
    }
}
