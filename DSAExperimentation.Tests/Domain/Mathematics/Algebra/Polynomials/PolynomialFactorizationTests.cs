using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Polynomials;

// Factorization over F_2: x^2 + 1 = (x + 1)^2 and x^2 + x = x(x + 1); the returned factor
// multiplicities reproduce the original polynomial under the polynomial ring's multiplication.
public sealed class PolynomialFactorizationTests
{
    [Fact]
    public void XSquaredPlusOne_FactorsAsSquareOfXPlusOne()
    {
        var polynomial = Polynomial<PrimeField<ModulusTwo>>.FromCoefficients(1, 0, 1);
        var factors = PolynomialFactorization.FactorMonic<ModulusTwo>(polynomial);

        Assert.Single(factors);
        Assert.Equal(Polynomial<PrimeField<ModulusTwo>>.FromCoefficients(1, 1), factors[0].Factor);
        Assert.Equal(2, factors[0].Multiplicity);
        Assert.Equal(polynomial, MultiplyFactors(factors));
    }

    [Fact]
    public void XSquaredPlusX_FactorsAsXTimesXPlusOne()
    {
        var polynomial = Polynomial<PrimeField<ModulusTwo>>.FromCoefficients(0, 1, 1);
        var factors = PolynomialFactorization.FactorMonic<ModulusTwo>(polynomial);

        Assert.Equal(2, factors.Count);
        Assert.Contains(factors, factor => factor.Factor.Equals(Polynomial<PrimeField<ModulusTwo>>.FromCoefficients(0, 1)) && factor.Multiplicity == 1);
        Assert.Contains(factors, factor => factor.Factor.Equals(Polynomial<PrimeField<ModulusTwo>>.FromCoefficients(1, 1)) && factor.Multiplicity == 1);
        Assert.Equal(polynomial, MultiplyFactors(factors));
    }

    private static Polynomial<PrimeField<ModulusTwo>> MultiplyFactors(
        List<(Polynomial<PrimeField<ModulusTwo>> Factor, int Multiplicity)> factors)
    {
        var product = Polynomial<PrimeField<ModulusTwo>>.One;

        foreach (var (factor, multiplicity) in factors)
        {
            for (var copy = 0; copy < multiplicity; copy++)
            {
                product = Polynomial<PrimeField<ModulusTwo>>.Multiply(product, factor);
            }
        }

        return product;
    }

    private readonly struct ModulusTwo : IPrimeModulus
    {
        public static long Value => 2;
    }

    // Both quadratics have discriminant 3, a non-residue modulo the Fermat prime 65,537, so neither has a root; there are
    // more quadratics over this field than an int counts.
    [Fact]
    public void TwoQuadraticsOverALargeField_AreFoundPastAnIntsCount()
    {
        var first = Polynomial<PrimeField<FermatPrime>>.FromCoefficients(32_774, 5, 1);
        var second = Polynomial<PrimeField<FermatPrime>>.FromCoefficients(32_780, 7, 1);
        var factors = PolynomialFactorization.FactorMonic<FermatPrime>(Polynomial<PrimeField<FermatPrime>>.Multiply(first, second));

        Assert.Equal([(first, 1), (second, 1)], factors);
    }

    [Fact]
    public void ConstantOneAndOtherwise_HaveNoFactorsOrAreRefused()
    {
        Assert.Empty(PolynomialFactorization.FactorMonic<FermatPrime>(Polynomial<PrimeField<FermatPrime>>.One));
        Assert.Throws<ArgumentException>(() => PolynomialFactorization.FactorMonic<FermatPrime>(Polynomial<PrimeField<FermatPrime>>.Zero));
        Assert.Throws<ArgumentException>(() => PolynomialFactorization.FactorMonic<FermatPrime>(Polynomial<PrimeField<FermatPrime>>.FromCoefficients(1, 2)));
    }

    // Coefficients that differ by the modulus are one field element, so the leading 2 is no term over two elements.
    [Fact]
    public void FromCoefficients_ReducesToTheFieldsResidues()
    {
        var reduced = Polynomial<PrimeField<ModulusTwo>>.FromCoefficients(-1, 3, 2);

        Assert.Equal(Polynomial<PrimeField<ModulusTwo>>.FromCoefficients(1, 1), reduced);
        Assert.Equal(1, reduced.Degree);
    }

    private readonly struct FermatPrime : IPrimeModulus
    {
        public static long Value => 65_537;
    }
}
