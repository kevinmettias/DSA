namespace DSAExperimentation.Values.Numbers.Integers.PrimeNumbers;

// The number of units modulo n, which is also the degree of the least polynomial over the rationals that a primitive n-th
// root of unity satisfies. Each prime p dividing n leaves (p - 1)/p of the residues.
/// <summary>Euler's totient function.</summary>
public static class EulerTotient
{
    /// <summary>Counts the integers from 1 to a number that share no factor with it.</summary>
    /// <param name="value">The number, positive.</param>
    /// <returns>How many are coprime to it.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is not positive.</exception>
    public static int Of(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);

        return PrimeFactorization.Distinct(value).Aggregate(value, (left, prime) => left / prime * (prime - 1));
    }
}
