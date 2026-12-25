using System.Numerics;

namespace DSAExperimentation.Transformations.Codes;

/// <summary>Huffman, arithmetic and LZW compression engines.</summary>
public static class CompressionAlgorithms
{
    /// <summary>Builds an optimal Huffman codebook from symbol frequencies.</summary>
    /// <param name="frequencies">Positive symbol frequencies.</param>
    /// <returns>The codebook.</returns>
    public static HuffmanCodebook BuildHuffman(IReadOnlyDictionary<char, int> frequencies)
    {
        ArgumentNullException.ThrowIfNull(frequencies);
        var queue = new PriorityQueue<HuffmanNode, (int Weight, long Tie)>();

        foreach (var pair in frequencies.Where(pair => pair.Value > 0))
        {
            queue.Enqueue(new HuffmanNode(pair.Key, pair.Value), (pair.Value, pair.Key));
        }

        if (queue.Count == 0)
        {
            return new HuffmanCodebook([], null);
        }

        while (queue.Count > 1)
        {
            var first = queue.Dequeue();
            var second = queue.Dequeue();
            var merged = new HuffmanNode(null, first.Weight + second.Weight, first, second);
            queue.Enqueue(merged, (merged.Weight, (long)merged.Weight + first.Weight + second.Weight));
        }

        var root = queue.Dequeue();
        var codes = new Dictionary<char, string>();
        Assign(root, string.Empty, codes);
        return new HuffmanCodebook(codes, root);
    }

    // Each letter cuts the interval of the text so far in proportion to the frequencies and keeps its own part. The
    // interval is held exactly, as low and width over one denominator, so no length of text runs out of precision. The
    // multiples of 2^-bits are no further apart than the interval is wide once 2^bits reaches 1/width, so one of them
    // lies in it, and that takes less than one bit more than the information in the text.
    /// <summary>Encodes text as a number in its interval, with exact arithmetic.</summary>
    /// <param name="text">The input text.</param>
    /// <param name="frequencies">The symbol frequencies; a symbol without a positive one cannot be encoded.</param>
    /// <returns>The shortest binary fraction that is sure to fit in the interval.</returns>
    public static ArithmeticCode ArithmeticalEncode(string text, IReadOnlyDictionary<char, int> frequencies)
    {
        ArgumentNullException.ThrowIfNull(text);
        var (parts, total) = Parts(frequencies);
        var (low, width, whole) = (BigInteger.Zero, BigInteger.One, BigInteger.One);

        foreach (var character in text)
        {
            if (!parts.TryGetValue(character, out var part))
            {
                throw new ArgumentException("The symbol has no frequency.", nameof(text));
            }

            low = (low * total) + (width * part.Below);
            width *= part.Frequency;
            whole *= total;
        }

        var bits = (int)(CeilingOfQuotient(whole, width) - 1).GetBitLength();
        return new ArithmeticCode(CeilingOfQuotient(low << bits, whole), bits);
    }

    /// <summary>Decodes an arithmetic-coded value for a known text length.</summary>
    /// <param name="code">The arithmetic code.</param>
    /// <param name="length">The original symbol count.</param>
    /// <param name="frequencies">The frequencies the text was encoded with.</param>
    /// <returns>The decoded text.</returns>
    public static string ArithmeticDecode(
        ArithmeticCode code,
        int length,
        IReadOnlyDictionary<char, int> frequencies)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        var (parts, total) = Parts(frequencies);
        var (value, whole) = (code.Code, BigInteger.One << code.PrecisionBits);

        if (value.Sign < 0 || value >= whole || (length > 0 && parts.Count == 0))
        {
            throw new ArgumentException("The code is not a fraction of an interval of these symbols.", nameof(code));
        }

        var result = new char[length];

        for (var position = 0; position < length; position++)
        {
            // The place of value/whole among the frequencies names the letter, and what is left over is its place inside
            // that letter's part.
            value *= total;
            var place = value / whole;
            var (symbol, part) = parts.First(pair => place < pair.Value.Below + pair.Value.Frequency);
            result[position] = symbol;
            value -= whole * part.Below;
            whole *= part.Frequency;
        }

        return new string(result);
    }

    /// <summary>LZW-encodes text to integer dictionary codes.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The code sequence.</returns>
    public static IReadOnlyList<int> LzwEncode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
        var nextCode = 0;

        foreach (var symbol in text.Distinct().Order())
        {
            dictionary[symbol.ToString()] = nextCode++;
        }

        var output = new List<int>();
        var current = string.Empty;

        foreach (var character in text)
        {
            var candidate = current + character;

            if (dictionary.ContainsKey(candidate))
            {
                current = candidate;
            }
            else
            {
                if (current.Length > 0)
                {
                    output.Add(dictionary[current]);
                }

                dictionary[candidate] = nextCode++;
                current = character.ToString();
            }
        }

        if (current.Length > 0)
        {
            output.Add(dictionary[current]);
        }

        return output;
    }

    /// <summary>LZW-decodes integer codes back to text.</summary>
    /// <param name="codes">The code sequence.</param>
    /// <param name="alphabet">The original symbol alphabet.</param>
    /// <returns>The decoded text.</returns>
    public static string LzwDecode(IReadOnlyList<int> codes, IEnumerable<char> alphabet)
    {
        ArgumentNullException.ThrowIfNull(codes);
        ArgumentNullException.ThrowIfNull(alphabet);

        if (codes.Count == 0)
        {
            return string.Empty;
        }

        var dictionary = new Dictionary<int, string>();

        foreach (var symbol in alphabet.Distinct().Order())
        {
            dictionary[dictionary.Count] = symbol.ToString();
        }

        var previous = dictionary[codes[0]];
        var result = new System.Text.StringBuilder(previous);

        for (var index = 1; index < codes.Count; index++)
        {
            var code = codes[index];
            string entry;

            if (dictionary.TryGetValue(code, out var existing))
            {
                entry = existing;
            }
            else
            {
                entry = previous + previous[0];
            }

            result.Append(entry);
            dictionary[dictionary.Count] = previous + entry[0];
            previous = entry;
        }

        return result.ToString();
    }

    private static BigInteger CeilingOfQuotient(BigInteger dividend, BigInteger divisor) =>
        (dividend + divisor - 1) / divisor;

    // The symbols in order, each with the sum of the frequencies before it.
    private static (SortedDictionary<char, (long Below, int Frequency)> Parts, long Total) Parts(
        IReadOnlyDictionary<char, int> frequencies)
    {
        ArgumentNullException.ThrowIfNull(frequencies);
        var parts = new SortedDictionary<char, (long Below, int Frequency)>();
        var total = 0L;

        foreach (var (symbol, frequency) in frequencies.Where(pair => pair.Value > 0).OrderBy(pair => pair.Key))
        {
            parts[symbol] = (total, frequency);
            total += frequency;
        }

        return (parts, total);
    }

    private static void Assign(HuffmanNode node, string prefix, Dictionary<char, string> codes)
    {
        if (node.Symbol is { } symbol)
        {
            codes[symbol] = prefix.Length == 0 ? "0" : prefix;
            return;
        }

        Assign(node.Left!, prefix + "0", codes);
        Assign(node.Right!, prefix + "1", codes);
    }
}

/// <summary>A binary fraction in the interval of an arithmetic-coded text.</summary>
/// <param name="Code">The bits of the fraction, read as an integer.</param>
/// <param name="PrecisionBits">How many bits the fraction has after the point, which is the length of the code.</param>
public sealed record ArithmeticCode(BigInteger Code, int PrecisionBits);
