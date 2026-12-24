using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Polynomials;

public sealed class LaurentPolynomialTests
{
    // (x + 1/x)⁴ = x⁴ + 4x² + 6 + 4x⁻² + x⁻⁴ by the binomial theorem.
    [Fact]
    public void APower_HasTheBinomialCoefficients()
    {
        var sum = new LaurentPolynomial((1, 1), (1, -1));
        var square = LaurentPolynomial.Multiply(sum, sum);

        Assert.Equal(new LaurentPolynomial((1, -4), (4, -2), (6, 0), (4, 2), (1, 4)), LaurentPolynomial.Multiply(square, square));
    }

    // (1 − x)(1 + x + x² + x³) = 1 − x⁴: three of the terms cancel.
    [Fact]
    public void TermsThatCancel_AreGone()
    {
        var product = LaurentPolynomial.Multiply(new((1, 0), (-1, 1)), new((1, 0), (1, 1), (1, 2), (1, 3)));

        Assert.Equal([(BigInteger.One, 0), (BigInteger.MinusOne, 4)], product.Terms);
        Assert.Equal(LaurentPolynomial.Identity, LaurentPolynomial.Combine(product, LaurentPolynomial.Invert(product)));
        Assert.Equal(product, LaurentPolynomial.Multiply(LaurentPolynomial.One, product));
    }

    [Fact]
    public void AReflection_NegatesTheExponents()
    {
        var polynomial = new LaurentPolynomial((2, 3), (-5, -1));

        Assert.Equal(new LaurentPolynomial((-5, 1), (2, -3)), polynomial.Reflected());
        Assert.NotEqual(polynomial, polynomial.Reflected());
        Assert.Equal(polynomial.GetHashCode(), new LaurentPolynomial((-5, -1), (1, 3), (1, 3)).GetHashCode());
        Assert.Equal("-5·x^-1 + 2·x^3", polynomial.ToString());
    }
}
