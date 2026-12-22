using DSAExperimentation.Domain.Mathematics.Codes;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Algorithms.Codes;

// Single-error syndrome decoding for a linear code: compute s = H r over the code's field using the
// parity-check matrix, leave r unchanged when s = 0, otherwise find the column of H equal to s and
// flip that coordinate. For the binary [7, 4, 3] Hamming code every nonzero syndrome is one column
// and the corrected word is the unique codeword within one error; an unmatched syndrome returns the
// word unchanged because no single error accounts for it. The field operations come from the code's
// field witness, so no finite-field arithmetic is repeated here.
/// <summary>Corrects a single error in a linear code from its parity-check syndrome.</summary>
public static class SyndromeDecoder
{
    /// <summary>Returns the codeword obtained by correcting at most one error in a received word.</summary>
    /// <typeparam name="TField">The field witness of the code.</typeparam>
    /// <typeparam name="TSymbol">The symbol type.</typeparam>
    /// <typeparam name="TCode">The linear code.</typeparam>
    /// <param name="received">The received word of the code's length.</param>
    /// <returns>The corrected word; the input when its syndrome matches no column.</returns>
    public static TSymbol[] Decode<TField, TSymbol, TCode>(TSymbol[] received)
        where TField : struct, IField<TSymbol>
        where TSymbol : notnull
        where TCode : struct, ILinearCode<TField, TSymbol>
    {
        if (received.Length != TCode.Length)
        {
            throw new ArgumentException("The received word does not have the code's length.", nameof(received));
        }

        var parityCheck = TCode.ParityCheckMatrix;
        var syndrome = new TSymbol[parityCheck.Length];
        var identity = EqualityComparer<TSymbol>.Default;

        for (var row = 0; row < parityCheck.Length; row++)
        {
            var sum = TField.Identity;

            for (var column = 0; column < TCode.Length; column++)
            {
                sum = TField.Combine(sum, TField.Multiply(parityCheck[row][column], received[column]));
            }

            syndrome[row] = sum;
        }

        if (syndrome.All(value => identity.Equals(value, TField.Identity)))
        {
            return [.. received];
        }

        for (var column = 0; column < TCode.Length; column++)
        {
            var matches = true;

            for (var row = 0; row < parityCheck.Length; row++)
            {
                matches &= identity.Equals(parityCheck[row][column], syndrome[row]);
            }

            if (!matches)
            {
                continue;
            }

            var corrected = (TSymbol[])received.Clone();
            corrected[column] = TField.Combine(corrected[column], TField.One);
            return corrected;
        }

        return [.. received];
    }
}
