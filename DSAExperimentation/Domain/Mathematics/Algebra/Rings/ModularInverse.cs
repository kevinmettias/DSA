using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// The multiplicative inverse modulo m. Modulo a prime, Fermat's little theorem (Domain/Mathematics/
// Modular's IPrimeModulus states it) gives it as a^(p - 2), one modular exponentiation. Modulo any m,
// a residue has an inverse exactly when it is coprime to m, and the extended Euclidean algorithm finds
// it: s a + t m = 1 makes s a = 1 modulo m. The two agree modulo a prime.
/// <summary>Multiplicative inverses modulo a prime by Fermat, and modulo any number by the extended Euclidean algorithm.</summary>
public static class ModularInverse
{
    // Fermat: a^(p - 1) is 1 modulo p, so a^(p - 2) is a's inverse.
    private const long FermatExponentOffset = 2;

    /// <summary>Finds a value's multiplicative inverse modulo a prime, as its (p - 2)th power.</summary>
    /// <typeparam name="TModulus">The prime modulus.</typeparam>
    /// <param name="value">The value to invert; it must not be a multiple of the modulus.</param>
    /// <returns>The residue that multiplies with the value to 1, modulo the prime.</returns>
    public static long ByFermat<TModulus>(long value)
        where TModulus : struct, IPrimeModulus
        => ModularPower.Of(value, TModulus.Value - FermatExponentOffset, TModulus.Value);

    /// <summary>Finds a value's multiplicative inverse modulo any number, by the extended Euclidean algorithm.</summary>
    /// <param name="value">The value to invert; it must be coprime to the modulus.</param>
    /// <param name="modulus">The modulus, at least 1; modulo 1 every residue is 0, its own inverse.</param>
    /// <returns>The residue from 0 below the modulus that multiplies with the value to 1, modulo it.</returns>
    /// <exception cref="ArgumentException">The value shares a factor with the modulus, so it has no inverse.</exception>
    public static long ByExtendedEuclid(long value, long modulus)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(modulus, 1);

        var residue = LeastResidue.Of(value, modulus);
        var (divisor, coefficient, _) = ExtendedEuclid.Of(residue, modulus);

        if (divisor != 1)
        {
            throw new ArgumentException("A value shares a factor with the modulus, so it has no inverse.", nameof(value));
        }

        return LeastResidue.Of(coefficient, modulus);
    }
}
