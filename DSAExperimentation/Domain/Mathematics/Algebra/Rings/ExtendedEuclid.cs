namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// Bézout's identity, found: Euclid's algorithm carries, beside each remainder, the coefficients that
// make it from the two numbers, so the last nonzero remainder, their greatest common divisor, comes
// with s and t such that s a + t b = gcd(a, b). Each remainder r = old - q r' keeps the invariant
// because its coefficients are formed the same way. The coefficients stay small, |s| <= b / g and
// |t| <= a / g, so they fit wherever the numbers do. An inverse modulo a composite m is the s of a
// residue coprime to m, which Fermat's power cannot give, and a pair of rows or columns combined by
// s and t, and by b / g and a / g, is a unimodular change that leaves gcd(a, b) where a was and 0 where
// b was: elimination over the residues modulo any m.
//
// Complexity law: O(log min(a, b)) divisions (Lamé).
/// <summary>The extended Euclidean algorithm: a greatest common divisor and Bézout's coefficients for it.</summary>
public static class ExtendedEuclid
{
    /// <summary>Finds gcd(a, b) and s, t with s a + t b = gcd(a, b).</summary>
    /// <param name="first">a, at least 0.</param>
    /// <param name="second">b, at least 0.</param>
    /// <returns>The greatest common divisor, 0 only when both are 0, and the coefficients of a and of b.</returns>
    public static (long Divisor, long First, long Second) Of(long first, long second)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);
        ArgumentOutOfRangeException.ThrowIfNegative(second);

        var (previous, remainder) = (first, second);
        var (previousFirst, coefficientFirst) = (1L, 0L);
        var (previousSecond, coefficientSecond) = (0L, 1L);

        while (remainder != 0)
        {
            var quotient = previous / remainder;
            (previous, remainder) = (remainder, previous - (quotient * remainder));
            (previousFirst, coefficientFirst) = (coefficientFirst, previousFirst - (quotient * coefficientFirst));
            (previousSecond, coefficientSecond) = (coefficientSecond, previousSecond - (quotient * coefficientSecond));
        }

        return (previous, previousFirst, previousSecond);
    }
}
