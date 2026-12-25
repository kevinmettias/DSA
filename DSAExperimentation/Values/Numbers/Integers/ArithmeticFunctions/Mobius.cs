using DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;

namespace DSAExperimentation.Values.Numbers.Integers.ArithmeticFunctions;

// The classical Mobius function: 1 for 1, 0 when a prime square divides n, otherwise (-1) to the
// number of distinct prime factors. The existing PrimeFactorization.Distinct yields the prime factors;
// arithmetic functions then satisfy mu * 1 = epsilon under Dirichlet convolution.
/// <summary>The number-theoretic Mobius function N+ -> {-1, 0, 1}.</summary>
public static class Mobius
{
    /// <summary>Computes the Mobius value at a positive integer.</summary>
    /// <param name="value">A positive integer.</param>
    /// <returns>1 for 1, 0 for a non-square-free number, otherwise -1 or 1 by factor parity.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not positive.</exception>
    public static int Value(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);

        if (value == 1)
        {
            return 1;
        }

        var distinct = 0;

        foreach (var prime in PrimeFactorization.Distinct(value))
        {
            if (value / prime % prime == 0)
            {
                return 0;
            }

            distinct++;
        }

        return distinct % 2 == 0 ? 1 : -1;
    }
}
