namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The three-qubit bit-flip repetition code.</summary>
public static class BitFlipCode
{
    /// <summary>Encodes one logical bit into three physical bits.</summary>
    /// <param name="logical">The logical bit.</param>
    /// <returns>The codeword.</returns>
    public static bool[] Encode(bool logical) => [logical, logical, logical];

    /// <summary>Decodes by majority vote, correcting one bit error.</summary>
    /// <param name="codeword">The three physical bits.</param>
    /// <returns>The logical bit.</returns>
    public static bool Decode(IReadOnlyList<bool> codeword)
    {
        ArgumentNullException.ThrowIfNull(codeword);
        if (codeword.Count != 3)
        {
            throw new ArgumentException("The repetition code has three physical bits.", nameof(codeword));
        }

        return codeword.Count(bit => bit) >= 2;
    }

    /// <summary>The two stabilizer syndrome bits Z₁Z₂ and Z₂Z₃.</summary>
    /// <param name="codeword">The three physical bits.</param>
    /// <returns>The syndrome bits; both zero exactly when the three bits are equal, as they are without errors.</returns>
    public static int[] Syndrome(IReadOnlyList<bool> codeword)
    {
        ArgumentNullException.ThrowIfNull(codeword);
        if (codeword.Count != 3)
        {
            throw new ArgumentException("The repetition code has three physical bits.", nameof(codeword));
        }

        return
        [
            (codeword[0] ^ codeword[1]) ? 1 : 0,
            (codeword[1] ^ codeword[2]) ? 1 : 0,
        ];
    }
}
