using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Operations.Semirings.Rings.Residues;

// value^exponent mod modulus by repeated squaring, which RepeatedCombination does. Which modulus a
// problem reports in is not part of it: LeetCode's 1_000_000_007 is LeetCodeModulus, at the
// LeetCode tier's root, and its callers pass it in - the split 17.6 draws between a classic
// algorithm and the convention that pins its content.
//
// long only, deliberately not generic: every step squares a value below `modulus`, so the modulus
// must keep (modulus - 1)^2 inside T. For long that is moduli up to about 3.03e9; for int it would
// be 46,341, below the moduli callers use. A generic signature would accept T = int and overflow.
//
// A negative value keeps a negative remainder (C#'s %), and exponent 0 - or any exponent <= 0 -
// gives 1 % modulus.
/// <summary>Modular exponentiation of longs by repeated squaring.</summary>
public static class ModularPower
{
    /// <summary>Raises a value to a power modulo a modulus, in O(log exponent) steps.</summary>
    /// <param name="value">The base, which may be negative.</param>
    /// <param name="exponent">The power to raise the base to; 0 or less gives 1 % modulus.</param>
    /// <param name="modulus">The modulus, small enough that (modulus - 1)^2 fits in a long.</param>
    /// <returns>
    /// The power modulo the modulus, with C#'s % sign rule: a negative base can give a negative result.
    /// </returns>
    /// <exception cref="DivideByZeroException">Thrown when <paramref name="modulus"/> is 0.</exception>
    public static long Of(long value, long exponent, long modulus) =>
        RepeatedCombination.Of(value % modulus, Math.Max(exponent, 0), 1 % modulus, new Product(modulus));

    private readonly struct Product(long modulus) : IBinaryOperation<long>
    {
        public long Combine(long left, long right) => left * right % modulus;
    }
}
