using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;
using DSAExperimentation.Operations.Semirings.Rings.Residues;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

// The linear-code subspace laws and minimum-distance claim over the [7, 4, 3] binary Hamming code:
// the zero word is in the code, codeword sums and scalar multiples stay in it, the code has 2^4
// codewords, and the least Hamming distance between distinct codewords equals the claimed 3.
public sealed class LinearCodeLawTests
{
    private static readonly long[] Zero = new long[HammingCode.Length];

    [Fact]
    public void ZeroWord_IsACodeword() => Assert.True(HammingCode.Contains(Zero));

    [Fact]
    public void SumOfAnyTwoCodewords_IsACodeword()
    {
        foreach (var left in HammingCode.Codewords)
        {
            foreach (var right in HammingCode.Codewords)
            {
                Assert.True(HammingCode.Contains(Sum(left, right)));
            }
        }
    }

    [Fact]
    public void ScalarMultipleOfEveryCodeword_IsACodeword()
    {
        foreach (var word in HammingCode.Codewords)
        {
            foreach (var scalar in new[] { 0L, 1L })
            {
                var scaled = word.Select(symbol => PrimeField<TwoStateLights>.Multiply(symbol, scalar)).ToArray();
                Assert.True(HammingCode.Contains(scaled));
            }
        }
    }

    [Fact]
    public void EveryCodeword_IsReachableByEncodingAMessage()
    {
        var encoded = HammingCode.Codewords
            .Select(codeword => HammingCode.Encode(MessageOf(codeword)))
            .ToList();

        Assert.Equal(1 << HammingCode.Dimension, encoded.Count);
        Assert.All(encoded, codeword => Assert.True(HammingCode.Contains(codeword)));
    }

    [Fact]
    public void MinimumDistance_ClaimIsExact()
    {
        var least = int.MaxValue;

        for (var left = 0; left < HammingCode.Codewords.Count; left++)
        {
            for (var right = left + 1; right < HammingCode.Codewords.Count; right++)
            {
                var distance = Distance(HammingCode.Codewords[left], HammingCode.Codewords[right]);
                least = Math.Min(least, distance);
            }
        }

        Assert.Equal(HammingCode.MinimumDistance, least);
    }

    [Fact]
    public void ShannonEntropy_HoldsTheStatedLaws()
    {
        Assert.Equal(0, ShannonEntropy.Of([1, 0]), 10);
        Assert.Equal(1, ShannonEntropy.Of([0.5, 0.5]), 10);
        Assert.Equal(Math.Log2(4), ShannonEntropy.Of([0.25, 0.25, 0.25, 0.25]), 10);
        Assert.True(ShannonEntropy.Of([0.75, 0.25]) > 0);
    }

    private static long[] Sum(long[] left, long[] right) =>
        left.Zip(right, (a, b) => PrimeField<TwoStateLights>.Combine(a, b)).ToArray();

    private static long[] MessageOf(long[] codeword) => [codeword[2], codeword[4], codeword[5], codeword[6]];

    private static int Distance(long[] left, long[] right) =>
        left.Zip(right, (a, b) => a == b ? 0 : 1).Sum();
}
