namespace DSAExperimentation.Transformations.Codes;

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
    /// <exception cref="ArgumentException">Thrown when the bits are not a sequence of whole codes.</exception>
    public string Decode(string bits)
    {
        ArgumentNullException.ThrowIfNull(bits);
        var text = new List<char>();
        var node = _root;

        foreach (var bit in bits)
        {
            node = Follow(node, bit);

            if (node is null)
            {
                throw new ArgumentException("The bits are not a sequence of codes of this codebook.", nameof(bits));
            }

            if (node.Symbol is { } symbol)
            {
                text.Add(symbol);
                node = _root;
            }
        }

        return node == _root
            ? new string([.. text])
            : throw new ArgumentException("The bits end inside a code.", nameof(bits));
    }

    // A tree of one symbol is a leaf with no branches, and its code is the single bit 0.
    private static HuffmanNode? Follow(HuffmanNode? node, char bit) => bit switch
    {
        '0' when node?.Symbol is not null => node,
        '0' => node?.Left,
        '1' => node?.Right,
        _ => null,
    };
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
