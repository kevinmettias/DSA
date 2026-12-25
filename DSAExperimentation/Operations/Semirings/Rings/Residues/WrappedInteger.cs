namespace DSAExperimentation.Operations.Semirings.Rings.Residues;

// The integers of a machine word: the residues modulo two to the width, each named by its member from −2^(w−1) up to
// 2^(w−1) − 1, which is two's complement. Sums, differences and products of residues do not depend on the names, so the
// laws of a ring are exact here and nothing is ever refused. CheckedInteger is the other choice for the same types: it
// gives the integer or no answer, where this one always gives an answer and it can be another integer.
//
// A quotient does depend on the names. It is the one of the two named integers, cut off towards 0, and it keeps no law:
// not even (a · b) / b is a, since a · b may have gone around.
/// <summary>The four operations on machine words of a fixed width.</summary>
/// <typeparam name="TWidth">The width of the words.</typeparam>
public readonly struct WrappedInteger<TWidth> : ILawfulArithmetic<long>, ISemiring<long>
    where TWidth : struct, IWordWidth
{
    private const int LongBits = 64;

    /// <inheritdoc/>
    public static long Zero => 0;

    // The only word of one bit other than 0 is named −1.
    /// <inheritdoc/>
    public static long One => FromInteger(1);

    /// <summary>The word that an integer goes around to.</summary>
    /// <param name="value">The integer.</param>
    /// <returns>The integer in the range of the words that differs from it by a multiple of two to the width.</returns>
    public static long FromInteger(long value) => value << (LongBits - TWidth.Bits) >> (LongBits - TWidth.Bits);

    /// <inheritdoc/>
    public static long Add(long left, long right) => FromInteger(unchecked(left + right));

    /// <inheritdoc/>
    public static long Subtract(long left, long right) => FromInteger(unchecked(left - right));

    /// <inheritdoc/>
    public static long Multiply(long left, long right) => FromInteger(unchecked(left * right));

    // The smallest long divided by −1 does not fit, and C# throws for it. Here it goes around to itself.
    /// <summary>Divides one word by another and drops the remainder.</summary>
    /// <param name="dividend">The word to divide.</param>
    /// <param name="divisor">The word to divide by, not 0.</param>
    /// <returns>The quotient of the two integers, cut off towards 0.</returns>
    /// <exception cref="DivideByZeroException">The divisor is 0.</exception>
    public static long Divide(long dividend, long divisor) =>
        divisor == -1 ? Subtract(0, dividend) : FromInteger(dividend / divisor);

    /// <summary>The laws of a ring hold exactly, and of a quotient only that a number divided by itself or by 1 is as usual.</summary>
    /// <param name="law">The law.</param>
    /// <returns>0, or <see langword="null"/> for the laws that a quotient would have to be exact for.</returns>
    public static double? ErrorOf(ArithmeticLaw law) =>
        law is ArithmeticLaw.QuotientUndoesProduct or ArithmeticLaw.QuotientIsExact ? null : 0;
}
