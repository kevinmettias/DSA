using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

// The complex numbers C = R[i]: i^2 = -1, the laws of a field over sample values up to floating-point rounding,
// conjugation and modulus, and zero having no inverse. How far rounding can take the laws is in RoundedSemiringLawTests.
public sealed class ComplexTests
{
    private const double Tolerance = 1e-12;

    private static readonly Complex[] Samples =
    [
        Complex.Zero,
        Complex.One,
        Complex.ImaginaryOne,
        new(1.0, 2.0),
        new(-3.0, 1.0),
        new(0.5, -0.25),
    ];

    [Fact]
    public void ImaginaryUnit_SquaresToMinusOne() =>
        AssertClose(new Complex(-1.0, 0.0), Complex.ImaginaryOne * Complex.ImaginaryOne);

    [Fact]
    public void FieldLaws_HoldOnSampleValues()
    {
        foreach (var value in Samples)
        {
            AssertClose(value, Complex.Add(value, Complex.Zero));
            AssertClose(Complex.Zero, value + -value);
            AssertClose(value, Complex.Multiply(value, Complex.One));
            AssertClose(Complex.Zero, Complex.Multiply(value, Complex.Zero));

            foreach (var other in Samples)
            {
                AssertClose(Complex.Add(value, other), Complex.Add(other, value));
                AssertClose(Complex.Multiply(value, other), Complex.Multiply(other, value));

                foreach (var third in Samples)
                {
                    AssertClose(
                        Complex.Add(Complex.Add(value, other), third),
                        Complex.Add(value, Complex.Add(other, third)));
                    AssertClose(
                        Complex.Multiply(Complex.Multiply(value, other), third),
                        Complex.Multiply(value, Complex.Multiply(other, third)));
                    AssertClose(
                        Complex.Multiply(value, Complex.Add(other, third)),
                        Complex.Add(Complex.Multiply(value, other), Complex.Multiply(value, third)));
                }
            }
        }

        foreach (var nonzero in Samples.Where(value => value != Complex.Zero))
        {
            var inverse = Complex.MultiplicativeInverse(nonzero);
            AssertClose(Complex.One, Complex.Multiply(nonzero, inverse));
            AssertClose(Complex.One, Complex.Multiply(inverse, nonzero));
        }
    }

    [Fact]
    public void Conjugate_AndMagnitude_HoldTheKnownFacts()
    {
        var value = new Complex(3.0, 4.0);

        Assert.Equal(new Complex(3.0, -4.0), Complex.Conjugate(value));
        Assert.Equal(5.0, Complex.Abs(value), 12);
        AssertClose(new Complex(25.0, 0.0), value * Complex.Conjugate(value));
        AssertClose(new Complex(1.0, 1.0), new Complex(2.0, 0.0) / new Complex(1.0, -1.0));
    }

    [Fact]
    public void MultiplicativeInverseOfZero_Throws() =>
        Assert.Throws<DivideByZeroException>(() => Complex.MultiplicativeInverse(Complex.Zero));

    private static void AssertClose(Complex expected, Complex actual)
    {
        Assert.Equal(expected.Real, actual.Real, Tolerance);
        Assert.Equal(expected.Imaginary, actual.Imaginary, Tolerance);
    }
}
