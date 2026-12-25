using System.Numerics;

namespace DSAExperimentation.Values.Numbers.Integers;

// The number from 0 up to the modulus that a value leaves the same remainder as. C#'s % answers with the sign of the
// value, so −1 % 5 is −1 and this is 4: an index that wraps round at either end, a residue in its one written form.
//
// The usual way to write it, (value % modulus + modulus) % modulus, leaves the type for a modulus above half its range,
// and divides twice. Adding only to a remainder below 0 does neither.
/// <summary>The remainder that is never negative.</summary>
public static class LeastResidue
{
    /// <summary>Finds the number from 0 to the modulus less one that differs from a value by a multiple of the modulus.</summary>
    /// <typeparam name="Integer">The integer type.</typeparam>
    /// <param name="value">The value, of either sign.</param>
    /// <param name="modulus">The modulus, above 0.</param>
    /// <returns>The value's least residue.</returns>
    /// <exception cref="DivideByZeroException">The modulus is 0.</exception>
    public static Integer Of<Integer>(Integer value, Integer modulus)
        where Integer : IBinaryInteger<Integer>
    {
        var remainder = value % modulus;

        return Integer.IsNegative(remainder) ? remainder + modulus : remainder;
    }
}
