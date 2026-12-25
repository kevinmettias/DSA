using DSAExperimentation.Transformations.LinearMaps.Groups;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Groups;

// The exponential where it is known in closed form - zero, a nilpotent matrix, a rotation's generator, a diagonal - and
// its one-parameter law e^((s+t)M) = e^(sM) e^(tM). The large norms are the ones a truncated series alone gets wrong.
public sealed partial class MatrixExponentialTests
{
    private const int Digits = 9;

    private static readonly double[,] Quarter = { { 0, -1 }, { 1, 0 } };

    public static TheoryData<double> Angles { get; } = [0.1, 1.0, 40.0, 300.0];

    [Fact]
    public void Of_ZeroTime_IsTheIdentity() => AssertClose(new double[,] { { 1, 0 }, { 0, 1 } }, MatrixExponential.Of(Quarter, 0));

    [Fact]
    public void Of_ANilpotentMatrix_IsItsFiniteSeries() =>
        AssertClose(
            new double[,] { { 1, 2, 3 + (2 * 5 / 2.0) }, { 0, 1, 5 }, { 0, 0, 1 } },
            MatrixExponential.Of(new double[,] { { 0, 2, 3 }, { 0, 0, 5 }, { 0, 0, 0 } }, 1));

    [Theory]
    [MemberData(nameof(Angles))]
    public void Of_ARotationsGenerator_TurnsByTheTime(double angle) =>
        AssertClose(
            new double[,] { { Math.Cos(angle), -Math.Sin(angle) }, { Math.Sin(angle), Math.Cos(angle) } },
            MatrixExponential.Of(Quarter, angle));

    [Fact]
    public void Of_ADecayingDiagonal_IsEachEntrysExponential() =>
        AssertClose(
            new double[,] { { Math.Exp(-60), 0 }, { 0, Math.Exp(-0.5) } },
            MatrixExponential.Of(new double[,] { { -120, 0 }, { 0, -1 } }, 0.5));

    [Fact]
    public void Of_ASumOfTimes_IsTheProductOfTheExponentials()
    {
        double[,] generator = { { -1.0, 0.7, 0.3 }, { 0.2, -0.5, 0.3 }, { 0.4, 0.4, -0.8 } };
        var (early, late) = (MatrixExponential.Of(generator, 1.3), MatrixExponential.Of(generator, 4.1));
        var product = new double[3, 3];

        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                product[row, column] = Enumerable.Range(0, 3).Sum(inner => early[row, inner] * late[inner, column]);
            }
        }

        AssertClose(product, MatrixExponential.Of(generator, 5.4));
    }

    [Fact]
    public void Of_AnInvalidMatrixOrTime_Throws()
    {
        Assert.Throws<ArgumentException>(() => MatrixExponential.Of(new double[0, 0], 1));
        Assert.Throws<ArgumentException>(() => MatrixExponential.Of(new double[2, 3], 1));
        Assert.Throws<ArgumentException>(() => MatrixExponential.Of(Quarter, -1));
        Assert.Throws<ArgumentException>(() => MatrixExponential.Of(new[,] { { double.NaN, 0 }, { 0, 1 } }, 1));
        Assert.Throws<ArgumentException>(() => MatrixExponential.Of(new[,] { { double.PositiveInfinity } }, 1));
    }

    private static void AssertClose(double[,] expected, double[,] actual)
    {
        Assert.Equal((expected.GetLength(0), expected.GetLength(1)), (actual.GetLength(0), actual.GetLength(1)));
        Assert.All(expected.Cast<double>().Zip(actual.Cast<double>()), pair => Assert.Equal(pair.First, pair.Second, Digits));
    }
}
