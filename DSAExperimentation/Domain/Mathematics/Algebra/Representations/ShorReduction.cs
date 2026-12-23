using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Shor's factoring reduction to the library's existing integer factorization.</summary>
public static class ShorReduction
{
    /// <summary>Factors an integer by the existing distinct-prime-factorization content.</summary>
    /// <param name="value">The integer to factor.</param>
    /// <returns>The distinct prime factors, ascending.</returns>
    public static long[] Factor(long value) => [.. Rings.PrimeFactorization.Distinct(value)];
}
