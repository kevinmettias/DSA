using DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Algorithms.Algebra.Polynomials;

// Factorization of a monic polynomial over the finite field F_p: long division by monic candidate
// divisors in increasing degree, counting repeated factors, using only PrimeField's field operations.
// For small finite fields and degrees this exact trial division is sufficient; no integer or
// multivariate factorization is attempted here. The returned factors are monic and their product
// with multiplicities equals the input.
/// <summary>Exact trial factorization of small monic polynomials over a finite prime field.</summary>
public static class PolynomialFactorization
{
    /// <summary>Factors a monic polynomial over F_p into monic irreducible factors with multiplicities.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="polynomial">A monic polynomial over the field.</param>
    /// <returns>Each irreducible factor and its multiplicity.</returns>
    public static List<(Polynomial<PrimeField<TModulus>> Factor, int Multiplicity)> FactorMonic<TModulus>(
        Polynomial<PrimeField<TModulus>> polynomial)
        where TModulus : struct, IPrimeModulus
    {
        if (polynomial.Degree < 0)
        {
            return [];
        }

        if (polynomial.Degree == 0)
        {
            return [(polynomial, 1)];
        }

        return FactorRemaining(polynomial);
    }

    private static List<(Polynomial<PrimeField<TModulus>> Factor, int Multiplicity)> FactorRemaining<TModulus>(
        Polynomial<PrimeField<TModulus>> polynomial)
        where TModulus : struct, IPrimeModulus
    {
        var factors = new List<(Polynomial<PrimeField<TModulus>>, int)>();
        var remaining = polynomial;

        for (var degree = 1; remaining.Degree >= 2 * degree; degree++)
        {
            foreach (var candidate in MonicPolynomials<TModulus>(degree))
            {
                var multiplicity = 0;

                while (TryDivide(remaining, candidate, out var quotient))
                {
                    remaining = quotient;
                    multiplicity++;
                }

                if (multiplicity > 0)
                {
                    factors.Add((candidate, multiplicity));
                }

                if (remaining.Degree < 2 * degree)
                {
                    break;
                }
            }
        }

        if (remaining.Degree > 0)
        {
            factors.Add((remaining, 1));
        }

        return factors;
    }

    private static IEnumerable<Polynomial<PrimeField<TModulus>>> MonicPolynomials<TModulus>(int degree)
        where TModulus : struct, IPrimeModulus
    {
        var count = 1;
        var modulus = (int)TModulus.Value;

        for (var index = 0; index < degree; index++)
        {
            count *= modulus;
        }

        for (var code = 0; code < count; code++)
        {
            var coefficients = new long[degree + 1];
            var rest = code;

            for (var index = 0; index < degree; index++)
            {
                coefficients[index] = rest % modulus;
                rest /= modulus;
            }

            coefficients[degree] = 1;
            yield return Polynomial<PrimeField<TModulus>>.FromCoefficients(coefficients);
        }
    }

    private static bool TryDivide<TModulus>(
        Polynomial<PrimeField<TModulus>> dividend,
        Polynomial<PrimeField<TModulus>> divisor,
        out Polynomial<PrimeField<TModulus>> quotient)
        where TModulus : struct, IPrimeModulus
    {
        if (divisor.Degree < 0 || dividend.Degree < divisor.Degree)
        {
            quotient = Polynomial<PrimeField<TModulus>>.Zero;
            return false;
        }

        var remainder = new long[dividend.Degree + 1];

        for (var index = 0; index < remainder.Length; index++)
        {
            remainder[index] = dividend.CoefficientAt(index);
        }

        var quotientCoefficients = new long[dividend.Degree - divisor.Degree + 1];
        var leadingInverse = PrimeField<TModulus>.MultiplicativeInverse(divisor.CoefficientAt(divisor.Degree));

        for (var degree = dividend.Degree - divisor.Degree; degree >= 0; degree--)
        {
            var factor = PrimeField<TModulus>.Multiply(remainder[degree + divisor.Degree], leadingInverse);
            quotientCoefficients[degree] = factor;

            for (var offset = 0; offset <= divisor.Degree; offset++)
            {
                var term = PrimeField<TModulus>.Multiply(factor, divisor.CoefficientAt(offset));
                var index = degree + offset;
                remainder[index] = PrimeField<TModulus>.Combine(remainder[index], PrimeField<TModulus>.Invert(term));
            }
        }

        for (var index = 0; index < divisor.Degree; index++)
        {
            if (!EqualityComparer<long>.Default.Equals(remainder[index], PrimeField<TModulus>.Identity))
            {
                quotient = Polynomial<PrimeField<TModulus>>.Zero;
                return false;
            }
        }

        quotient = Polynomial<PrimeField<TModulus>>.FromCoefficients(quotientCoefficients);
        return true;
    }
}
