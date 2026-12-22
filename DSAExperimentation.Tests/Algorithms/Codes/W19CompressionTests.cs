using DSAExperimentation.Algorithms.Codes;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Algorithms.Codes;

// W19: Huffman coding is prefix-free, achieves the known optimal weighted length, and respects the
// entropy lower bound and Kraft inequality; arithmetic coding decodes what it encodes; LZW round-trips.
public sealed class W19CompressionTests
{
    [Fact]
    public void Huffman_IsOptimalPrefixFreeAndEntropyBounded()
    {
        var frequencies = new Dictionary<char, int> { ['a'] = 5, ['b'] = 4, ['c'] = 2, ['d'] = 1 };
        var codebook = CompressionAlgorithms.BuildHuffman(frequencies);
        var text = "aaaaabbbbccd";

        var encoded = codebook.Encode(text);
        var decoded = codebook.Decode(encoded);

        Assert.Equal(text, decoded);
        Assert.True(codebook.KraftSum <= 1.0 + 1e-9);
        var expectedLength = frequencies.Sum(pair => pair.Value * codebook.Codes[pair.Key].Length) / (double)text.Length;
        Assert.Equal(22.0 / 12.0, expectedLength, 9);

        var probabilities = frequencies.Values.Select(value => value / (double)frequencies.Values.Sum()).ToArray();
        var entropy = ShannonEntropy.Of(probabilities);
        Assert.True(expectedLength >= entropy - 1e-9);
    }

    [Fact]
    public void ArithmeticCoding_RoundTrips()
    {
        var frequencies = new Dictionary<char, int> { ['a'] = 3, ['b'] = 2, ['c'] = 1 };
        const string text = "abcaabbc";
        var code = CompressionAlgorithms.ArithmeticalEncode(text, frequencies);

        Assert.Equal(text, CompressionAlgorithms.ArithmeticDecode(code, text.Length, frequencies));
    }

    [Fact]
    public void Lzw_RoundTripsKnownText()
    {
        const string text = "TOBEORNOTTOBEORTOBEORNOT";
        var codes = CompressionAlgorithms.LzwEncode(text);

        Assert.Equal(text, CompressionAlgorithms.LzwDecode(codes, "TOBEORN"));
    }
}
