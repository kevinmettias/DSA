using System.Numerics;

namespace DSAExperimentation.Algorithms.Codes;

/// <summary>A Huffman codebook with prefix-free codes and decoding tree.</summary>
public sealed class HuffmanCodebook
{
    private readonly Dictionary<char, string> _codes;
    private readonly HuffmanNode? _root;

    internal HuffmanCodebook(Dictionary<char, string> codes, HuffmanNode? root)
    {
        _codes = codes;
        _root = root;
    }

    /// <summary>The code assigned to each symbol.</summary>
    public IReadOnlyDictionary<char, string> Codes => _codes;

    /// <summary>The Kraft sum Σ 2^-length, at most 1 for a prefix-free code.</summary>
    public double KraftSum => _codes.Values.Sum(code => Math.Pow(2.0, -code.Length));

    /// <summary>Encodes text using the codebook.</summary>
    /// <param name="text">The source text.</param>
    /// <returns>The concatenated code bits.</returns>
    public string Encode(string text) => string.Concat(text.Select(character => _codes[character]));

    /// <summary>Decodes a bit string using the Huffman tree.</summary>
    /// <param name="bits">The encoded bits.</param>
    /// <returns>The decoded text.</returns>
    public string Decode(string bits)
    {
        ArgumentNullException.ThrowIfNull(bits);

        if (_root is null)
        {
            return string.Empty;
        }

        var text = new List<char>();
        var node = _root;

        foreach (var bit in bits)
        {
            node = bit == '0' ? node.Left! : node.Right!;

            if (node.Symbol is { } symbol)
            {
                text.Add(symbol);
                node = _root;
            }
        }

        return new string([.. text]);
    }
}

/// <summary>A Huffman tree node.</summary>
public sealed class HuffmanNode
{
    internal HuffmanNode(char? symbol, int weight, HuffmanNode? left = null, HuffmanNode? right = null)
    {
        Symbol = symbol;
        Weight = weight;
        Left = left;
        Right = right;
    }

    /// <summary>The leaf symbol, or null for an internal node.</summary>
    public char? Symbol { get; }

    /// <summary>The frequency weight.</summary>
    public int Weight { get; }

    /// <summary>The left child.</summary>
    public HuffmanNode? Left { get; }

    /// <summary>The right child.</summary>
    public HuffmanNode? Right { get; }
}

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

    /// <summary>Encodes text with an exact rational interval arithmetic coder.</summary>
    /// <param name="text">The input text.</param>
    /// <param name="frequencies">Positive symbol frequencies.</param>
    /// <param name="precisionBits">The dyadic interval precision.</param>
    /// <returns>The code value and precision.</returns>
    public static ArithmeticCode ArithmeticalEncode(
        string text,
        IReadOnlyDictionary<char, int> frequencies,
        int precisionBits = 1024)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(frequencies);
        var total = frequencies.Values.Sum();
        var low = BigInteger.Zero;
        var high = BigInteger.One << precisionBits;

        foreach (var character in text)
        {
            if (!frequencies.TryGetValue(character, out var frequency) || frequency <= 0)
            {
                throw new ArgumentException("The symbol has no frequency.", nameof(text));
            }

            var cumulative = Cumulative(frequencies, character);
            var width = high - low;
            var newHigh = low + (width * (cumulative + frequency) / total);
            var newLow = low + (width * cumulative / total);
            low = newLow;
            high = newHigh;
        }

        return new ArithmeticCode(low, precisionBits);
    }

    /// <summary>Decodes an arithmetic-coded value for a known text length.</summary>
    /// <param name="code">The arithmetic code.</param>
    /// <param name="length">The original symbol count.</param>
    /// <param name="frequencies">Positive symbol frequencies.</param>
    /// <returns>The decoded text.</returns>
    public static string ArithmeticDecode(
        ArithmeticCode code,
        int length,
        IReadOnlyDictionary<char, int> frequencies)
    {
        ArgumentNullException.ThrowIfNull(frequencies);
        var total = frequencies.Values.Sum();
        var low = BigInteger.Zero;
        var high = BigInteger.One << code.PrecisionBits;
        var value = code.Code;
        var result = new char[length];
        var symbols = frequencies.Where(pair => pair.Value > 0).OrderBy(pair => pair.Key).ToArray();

        for (var position = 0; position < length; position++)
        {
            var cumulative = 0;
            var selected = symbols[0].Key;
            var selectedLow = 0;
            var selectedFrequency = symbols[0].Value;
            var width = high - low;

            foreach (var (symbol, frequency) in symbols)
            {
                var upper = low + (width * (cumulative + frequency) / total);

                if (value < upper)
                {
                    selected = symbol;
                    selectedLow = cumulative;
                    selectedFrequency = frequency;
                    break;
                }

                cumulative += frequency;
            }

            result[position] = selected;
            var newHigh = low + (width * (selectedLow + selectedFrequency) / total);
            var newLow = low + (width * selectedLow / total);
            low = newLow;
            high = newHigh;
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

    private static int Cumulative(IReadOnlyDictionary<char, int> frequencies, char symbol)
    {
        var sum = 0;

        foreach (var pair in frequencies.OrderBy(pair => pair.Key))
        {
            if (pair.Key == symbol)
            {
                return sum;
            }

            if (pair.Value > 0)
            {
                sum += pair.Value;
            }
        }

        return sum;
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

/// <summary>An arithmetic-coded integer value at a dyadic precision.</summary>
/// <param name="Code">The lower interval representative.</param>
/// <param name="PrecisionBits">The dyadic interval precision in bits.</param>
public sealed record ArithmeticCode(BigInteger Code, int PrecisionBits);
