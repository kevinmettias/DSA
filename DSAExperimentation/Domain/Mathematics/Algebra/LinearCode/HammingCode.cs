using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;

namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

// The [7, 4, 3] binary Hamming code over F_2. Positions 1..7 are the nonzero 3-bit columns of the
// parity-check matrix, so a single error's syndrome is the binary index of the corrupted position;
// data bits sit at positions 3, 5, 6 and 7 (zero-based indices 2, 4, 5 and 6), parity bits at 1, 2
// and 4. The minimum distance is 3, so a single error is always corrected. The witness reuses the
// existing prime-modulus field arithmetic through PrimeField<TwoStateLights> rather than writing a
// second F_2 implementation. All sixteen codewords are materialized once for the subspace and
// minimum-distance laws.
/// <summary>The binary [7, 4, 3] Hamming code as a linear code over F_2.</summary>
public readonly struct HammingCode : ILinearCode<PrimeField<TwoStateLights>, long>
{
    private const int MessageBits = 4;
    private const int CodewordBits = 7;
    private const int Distance = 3;

    private static readonly long[][] Check =
    [
        [1, 0, 1, 0, 1, 0, 1],
        [0, 1, 1, 0, 0, 1, 1],
        [0, 0, 0, 1, 1, 1, 1],
    ];

    private static readonly IReadOnlyList<long[]> AllCodewords = BuildCodewords();

    /// <inheritdoc/>
    public static int Length => CodewordBits;

    /// <inheritdoc/>
    public static int Dimension => MessageBits;

    /// <inheritdoc/>
    public static int MinimumDistance => Distance;

    /// <inheritdoc/>
    public static long[][] ParityCheckMatrix => Check;

    /// <inheritdoc/>
    public static IReadOnlyList<long[]> Codewords => AllCodewords;

    /// <inheritdoc/>
    public static long[] Encode(long[] message)
    {
        if (message.Length != MessageBits)
        {
            throw new ArgumentException("The Hamming code encodes four message bits.", nameof(message));
        }

        var code = new long[CodewordBits];
        code[2] = message[0];
        code[4] = message[1];
        code[5] = message[2];
        code[6] = message[3];
        code[0] = Add(Add(code[2], code[4]), code[6]);
        code[1] = Add(Add(code[2], code[5]), code[6]);
        code[3] = Add(Add(code[4], code[5]), code[6]);
        return code;
    }

    /// <inheritdoc/>
    public static bool Contains(long[] word) =>
        word.Length == CodewordBits && AllCodewords.Any(codeword => codeword.SequenceEqual(word));

    private static IReadOnlyList<long[]> BuildCodewords()
    {
        var codewords = new List<long[]>(1 << MessageBits);

        for (var mask = 0; mask < 1 << MessageBits; mask++)
        {
            var message = new long[MessageBits];

            for (var bit = 0; bit < MessageBits; bit++)
            {
                message[bit] = (mask >> bit) & 1;
            }

            codewords.Add(Encode(message));
        }

        return codewords;
    }

    private static long Add(long left, long right) => PrimeField<TwoStateLights>.Combine(left, right);
}
