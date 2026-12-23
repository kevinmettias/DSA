using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Rings;

// The complex field C = R[i]: i^2 = -1, additive and multiplicative field laws over sample values
// up to floating-point rounding, conjugation and modulus, and zero having no inverse.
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
            AssertClose(value, Complex.Combine(value, Complex.Identity));
            AssertClose(Complex.Identity, Complex.Combine(value, Complex.Invert(value)));
            AssertClose(value, Complex.Multiply(value, Complex.One));
            AssertClose(Complex.Identity, Complex.Multiply(value, Complex.Identity));

            foreach (var other in Samples)
            {
                AssertClose(Complex.Combine(value, other), Complex.Combine(other, value));
                AssertClose(Complex.Multiply(value, other), Complex.Multiply(other, value));

                foreach (var third in Samples)
                {
                    AssertClose(
                        Complex.Combine(Complex.Combine(value, other), third),
                        Complex.Combine(value, Complex.Combine(other, third)));
                    AssertClose(
                        Complex.Multiply(Complex.Multiply(value, other), third),
                        Complex.Multiply(value, Complex.Multiply(other, third)));
                    AssertClose(
                        Complex.Multiply(value, Complex.Combine(other, third)),
                        Complex.Combine(Complex.Multiply(value, other), Complex.Multiply(value, third)));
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
