using System.Numerics;

namespace DSAExperimentation.Values.Numbers;

// How far one rounded operation can be from the exact one. IEEE 754 rounds to the nearest representable number, so the
// result of +, −, × or ÷ is the exact one times 1 + δ with |δ| at most half the gap between 1 and the number after it,
// as long as the result neither overflows nor falls below the normal range. That half gap is the unit roundoff.
//
// It is not T.Epsilon, which in .NET is the smallest number above 0 and says nothing about rounding.
/// <summary>The relative error of rounded arithmetic.</summary>
public static class RoundingError
{
    /// <summary>The largest relative error of one rounded operation: half the gap between 1 and the next number.</summary>
    /// <typeparam name="TNumber">A binary floating-point type.</typeparam>
    /// <returns>2^−53 for <see cref="double"/>, 2^−24 for <see cref="float"/>.</returns>
    public static double Unit<TNumber>()
        where TNumber : IFloatingPointIeee754<TNumber> =>
        double.CreateChecked(TNumber.BitIncrement(TNumber.One) - TNumber.One) / 2;
}
