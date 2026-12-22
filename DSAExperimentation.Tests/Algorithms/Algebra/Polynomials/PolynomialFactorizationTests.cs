using DSAExperimentation.Algorithms.Algebra.Polynomials;
using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Tests.Algorithms.Algebra.Polynomials;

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
}
