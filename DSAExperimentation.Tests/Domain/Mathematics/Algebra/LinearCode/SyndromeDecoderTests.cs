using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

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
}
