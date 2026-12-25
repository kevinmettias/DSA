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
    private const double Half = 0.5;

    /// <summary>The largest relative error of one rounded operation: half the gap between 1 and the next number.</summary>
    /// <typeparam name="TNumber">A binary floating-point type.</typeparam>
    /// <returns>2^−53 for <see cref="double"/>, 2^−24 for <see cref="float"/>.</returns>
    public static double Unit<TNumber>()
        where TNumber : IFloatingPointIeee754<TNumber> =>
        double.CreateChecked(TNumber.BitIncrement(TNumber.One) - TNumber.One) * Half;

    // One factor 1 + δ for each of k operations in a row, with |δ| at most u, makes a factor within k·u ∕ (1 − k·u) of 1
    // (Higham, Accuracy and Stability of Numerical Algorithms, lemma 3.1, where it is written γ). A sum of n values in
    // any grouping passes each value through at most n − 1 additions, so it is off by at most γ of n − 1 times the sum
    // of the sizes, and two groupings differ by at most twice that.
    /// <summary>The largest relative error of a chain of rounded operations, each working on the last one's result.</summary>
    /// <param name="roundoff">The largest relative error of one operation.</param>
    /// <param name="operations">How many operations the chain has.</param>
    /// <returns>k·u ∕ (1 − k·u) for k operations of roundoff u, which is 0 where nothing rounds.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A number is negative, or the chain is so long that its errors can add up to the size of the result, which leaves nothing known of it.
    /// </exception>
    public static double Accumulated(double roundoff, long operations)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(roundoff);
        ArgumentOutOfRangeException.ThrowIfNegative(operations);
        var together = roundoff * operations;
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(together, 1.0, nameof(operations));

        return together / (1 - together);
    }
}
