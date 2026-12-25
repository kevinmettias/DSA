using DSAExperimentation.Transformations.RealFunctions.Interpolation;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Interpolation;

public sealed class BernsteinPolynomialTests
{
    private const int Digits = 12;

    private static readonly double[] Places = [0, 0.125, 0.3, 0.5, 0.9, 1];

    [Fact]
    public void Evaluate_AgreesWithTheSumOverTheBasis()
    {
        double[] coefficients = [3, -1, 4, 1, -5, 9];

        Assert.All(Places, place => Assert.Equal(
            BernsteinPolynomial.Basis(coefficients.Length - 1, new(place)).Zip(coefficients, (basis, coefficient) => basis * coefficient).Sum(),
            BernsteinPolynomial.Evaluate(coefficients, new(place)),
            Digits));
    }

    // The mean number of successes in n trials is n·t.
    [Fact]
    public void Evaluate_CoefficientsOnALine_GiveTheLine() =>
        Assert.All(Places, place => Assert.Equal(5 * place, BernsteinPolynomial.Evaluate([0, 1, 2, 3, 4, 5], new(place)), Digits));

    [Fact]
    public void Basis_AddsUpToOne() =>
        Assert.All(Places, place => Assert.Equal(1.0, BernsteinPolynomial.Basis(4, new(place)).Sum(), Digits));

    [Fact]
    public void Evaluate_NoCoefficients_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BernsteinPolynomial.Evaluate([], new(0.5)));
}
