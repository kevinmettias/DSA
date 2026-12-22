using DSAExperimentation.Algorithms.NumberTheory;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// The finite field F_p as a static witness over long residues, built from an existing prime modulus
// witness rather than repeating its arithmetic: addition, negation and multiplication reduce modulo
// IPrimeModulus.Value, and inversion is ModularInverse.ByFermat's existing implementation. The
// element type is long for the same reason IModulus uses long: residues stay in 0..p-1 and products
// fit a long for every allowed prime modulus.
/// <summary>The prime field F_p over long residues, for a prime modulus witness.</summary>
/// <typeparam name="TModulus">The prime modulus.</typeparam>
public readonly struct PrimeField<TModulus> : IField<long>
    where TModulus : struct, IPrimeModulus
{
    /// <summary>The additive identity, 0.</summary>
    public static long Identity => 0;

    /// <summary>The multiplicative identity, 1.</summary>
    public static long One => 1;

    /// <summary>Adds two residues modulo p.</summary>
    /// <param name="left">One residue.</param>
    /// <param name="right">The other residue.</param>
    /// <returns>Their sum reduced modulo p.</returns>
    public static long Combine(long left, long right) => Mod(left + right);

    /// <summary>Negates a residue modulo p.</summary>
    /// <param name="value">The residue.</param>
    /// <returns>The additive inverse reduced modulo p.</returns>
    public static long Invert(long value) => Mod(-value);

    /// <summary>Multiplies two residues modulo p.</summary>
    /// <param name="left">One residue.</param>
    /// <param name="right">The other residue.</param>
    /// <returns>Their product reduced modulo p.</returns>
    public static long Multiply(long left, long right) => Mod(left * right);

    /// <summary>Finds a nonzero residue's multiplicative inverse modulo p.</summary>
    /// <param name="value">A nonzero residue.</param>
    /// <returns>The inverse residue.</returns>
    public static long MultiplicativeInverse(long value) => ModularInverse.ByFermat<TModulus>(value);

    private static long Mod(long value) => ((value % TModulus.Value) + TModulus.Value) % TModulus.Value;
}
