namespace DSAExperimentation.Operations.Semirings.Rings;

// Bézout's identity for two numbers of at least 0: s and t such that s a + t b = gcd(a, b). EuclideanAlgorithm finds them in
// any ring that divides, and this is the form for longs, whose divisor is never negative. An inverse modulo a composite m
// is the s of a residue coprime to m, which Fermat's power cannot give, and a pair of rows or columns combined by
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

        return EuclideanAlgorithm.WithCoefficients<CheckedInteger<long>, long>(first, second);
    }
}
