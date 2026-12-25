using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

// Syndrome decoding of the binary [7, 4, 3] Hamming code: a known message encodes to its codeword,
// every single-bit corruption of every codeword is restored, and an uncorrupted word passes unchanged.
public sealed class SyndromeDecoderTests
{
    [Fact]
    public void KnownMessage_EncodesAndCorrectsASingleError()
    {
        var expected = new long[] { 0, 1, 1, 0, 0, 1, 1 };
        var codeword = HammingCode.Encode([1, 0, 1, 1]);

        Assert.Equal(expected, codeword);

        var corrupted = (long[])codeword.Clone();
        corrupted[4] = PrimeField<TwoStateLights>.Combine(corrupted[4], PrimeField<TwoStateLights>.One);

        var decoded = SyndromeDecoder.Decode<PrimeField<TwoStateLights>, long, HammingCode>(corrupted);

        Assert.Equal(expected, decoded);
    }

    [Fact]
    public void EverySingleBitError_IsCorrected()
    {
        foreach (var codeword in HammingCode.Codewords)
        {
            for (var position = 0; position < HammingCode.Length; position++)
            {
                var corrupted = (long[])codeword.Clone();
                corrupted[position] = PrimeField<TwoStateLights>.Combine(
                    corrupted[position], PrimeField<TwoStateLights>.One);

                var decoded = SyndromeDecoder.Decode<PrimeField<TwoStateLights>, long, HammingCode>(corrupted);

                Assert.Equal(codeword, decoded);
            }
        }
    }

    [Fact]
    public void UncorruptedCodeword_IsReturnedUnchanged()
    {
        foreach (var codeword in HammingCode.Codewords)
        {
            var decoded = SyndromeDecoder.Decode<PrimeField<TwoStateLights>, long, HammingCode>(codeword);
            Assert.Equal(codeword, decoded);
        }
    }

    // Over three symbols an error has a size as well as a place: the ternary [4, 2, 3] Hamming code.
    [Fact]
    public void EverySingleErrorOverThreeSymbols_IsCorrected()
    {
        foreach (var codeword in TernaryHammingCode.Codewords)
        {
            for (var position = 0; position < TernaryHammingCode.Length; position++)
            {
                for (var error = 1; error < 3; error++)
                {
                    var corrupted = (long[])codeword.Clone();
                    corrupted[position] = (corrupted[position] + error) % 3;

                    Assert.Equal(codeword, SyndromeDecoder.Decode<PrimeField<ThreeSymbols>, long, TernaryHammingCode>(corrupted));
                }
            }
        }
    }

    private readonly struct ThreeSymbols : DSAExperimentation.Operations.Semirings.Rings.Residues.IPrimeModulus
    {
        public static long Value => 3;
    }

    private readonly struct TernaryHammingCode : ILinearCode<PrimeField<ThreeSymbols>, long>
    {
        public static int Length => 4;

        public static int Dimension => 2;

        public static int MinimumDistance => 3;

        public static long[][] ParityCheckMatrix => [[2, 2, 1, 0], [2, 1, 0, 1]];

        public static IReadOnlyList<long[]> Codewords =>
            [.. Enumerable.Range(0, 9).Select(message => Encode([message / 3, message % 3]))];

        public static long[] Encode(long[] message) =>
            [message[0], message[1], (message[0] + message[1]) % 3, (message[0] + 2 * message[1]) % 3];

        public static bool Contains(long[] word) => word.SequenceEqual(Encode(word[..2]));
    }
}
