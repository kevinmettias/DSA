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

    // 1,200 letters of one bit each: a fixed interval of 1,024 bits runs out before the end of the text.
    [Fact]
    public void ArithmeticCoding_RoundTripsATextLongerThanAnyFixedPrecision()
    {
        var text = string.Concat(Enumerable.Repeat("ab", 600));
        var frequencies = new Dictionary<char, int> { ['a'] = 1, ['b'] = 1 };
        var code = CompressionAlgorithms.ArithmeticalEncode(text, frequencies);

        Assert.Equal(text, CompressionAlgorithms.ArithmeticDecode(code, text.Length, frequencies));
    }

    // The point of the code: within two bits of the information in the text, however uneven the letters are.
    [Fact]
    public void ArithmeticCoding_SpendsAtMostTwoBitsMoreThanTheInformation()
    {
        var text = new string('a', 300) + "b" + new string('a', 300);
        var frequencies = new Dictionary<char, int> { ['a'] = 600, ['b'] = 1 };
        var code = CompressionAlgorithms.ArithmeticalEncode(text, frequencies);
        var information = text.Sum(letter => -Math.Log2(frequencies[letter] / 601.0));

        Assert.Equal(text, CompressionAlgorithms.ArithmeticDecode(code, text.Length, frequencies));
        Assert.InRange(code.PrecisionBits, information, information + 2.0);
    }

    [Fact]
    public void Huffman_WithOneSymbol_SpendsABitOnEachLetter()
    {
        var codebook = CompressionAlgorithms.BuildHuffman(new Dictionary<char, int> { ['z'] = 4 });

        Assert.Equal("0000", codebook.Encode("zzzz"));
        Assert.Equal("zzzz", codebook.Decode("0000"));
    }

    [Fact]
    public void Huffman_RefusesBitsThatEndInsideACode()
    {
        var codebook = CompressionAlgorithms.BuildHuffman(new Dictionary<char, int> { ['a'] = 5, ['b'] = 1, ['c'] = 1 });
        var bits = codebook.Encode("ab");

        Assert.Throws<ArgumentException>(() => codebook.Decode(bits[..^1]));
    }
}
