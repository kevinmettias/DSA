using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

// A linear code over a field F: a vector subspace of F^Length, with systematic message encoding
// from F^Dimension to F^Length, a parity-check matrix H whose rows span the orthogonal complement,
// and a claimed minimum Hamming distance. The contract states the code and its generator/check
// data; the syndrome-decoding engine in Algorithms/Codes corrects one error from H. The subspace
// laws are: the zero word is a codeword, codewords add to codewords, and scalar multiples of
// codewords are codewords; the minimum-distance claim is that the least Hamming distance between
// distinct codewords equals MinimumDistance. Every law is checked by the code law suite, not here.
/// <summary>A linear code over a finite field, with its parity-check matrix and minimum-distance claim.</summary>
/// <typeparam name="TField">The field witness for the symbols.</typeparam>
/// <typeparam name="TSymbol">The symbol type, a residue of TField.</typeparam>
public interface ILinearCode<TField, TSymbol>
    where TField : struct, IField<TSymbol>
    where TSymbol : notnull
{
    /// <summary>The codeword length n.</summary>
    static abstract int Length { get; }

    /// <summary>The message length k; the code has q^k codewords for a q-element field.</summary>
    static abstract int Dimension { get; }

    /// <summary>The claimed minimum Hamming distance between distinct codewords.</summary>
    static abstract int MinimumDistance { get; }

    /// <summary>The parity-check matrix H: n - k rows, Length columns, in field symbols.</summary>
    static abstract TSymbol[][] ParityCheckMatrix { get; }

    /// <summary>Every codeword in the code, for the finite law checks.</summary>
    static abstract IReadOnlyList<TSymbol[]> Codewords { get; }

    /// <summary>Encodes a message of Dimension symbols into a codeword of Length symbols.</summary>
    /// <param name="message">The message to encode.</param>
    /// <returns>The codeword.</returns>
    static abstract TSymbol[] Encode(TSymbol[] message);

    /// <summary>Says whether a word of Length symbols is a codeword.</summary>
    /// <param name="word">The word to test.</param>
    /// <returns>True when the word belongs to the code.</returns>
    static abstract bool Contains(TSymbol[] word);
}
