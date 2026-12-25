using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// A radix trie as the compressed configuration of the prefix map (ARCHITECTURE 21.10): every edge carries
// the run of letters it spans, so a node exists only where a key ends or a branch splits. Insertion
// compares the new key against an edge's label and splits the edge where the two diverge; a lookup
// compares whole edge labels instead of descending one letter per node. The representation changes,
// not the prefix-map guarantee: the same keys, values, prefixes and count answer as the unsplit trie.
/// <summary>A string map with prefix queries, stored in a compressed radix trie.</summary>
/// <typeparam name="TValue">The value each key maps to.</typeparam>
public sealed class RadixTrie<TValue> : IPrefixMap<TValue>
{
    private readonly Node _root = new();

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <inheritdoc/>
    public void Set(string key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        var node = _root;
        var position = 0;

        while (position < key.Length)
        {
            var first = key[position];

            if (!node.Children.TryGetValue(first, out var edge))
            {
                var child = new Node();
                node.Children.Add(first, new Edge(key[position..], child));
                node = child;
                break;
            }

            var common = CommonPrefixLength(edge.Label, key.AsSpan(position));

            if (common == edge.Label.Length)
            {
                node = edge.Target;
                position += common;
                continue;
            }

            var split = new Node();
            var oldSuffix = edge.Label[common..];
            split.Children.Add(oldSuffix[0], new Edge(oldSuffix, edge.Target));
            node.Children[first] = new Edge(edge.Label[..common], split);

            if (position + common == key.Length)
            {
                node = split;
                break;
            }

            var newcomer = new Node();
            var newSuffix = key[(position + common)..];
            split.Children.Add(newSuffix[0], new Edge(newSuffix, newcomer));
            node = newcomer;
            break;
        }

        if (!node.IsKey)
        {
            node.IsKey = true;
            Count++;
        }

        node.Value = value;
    }

    /// <inheritdoc/>
    public bool HasKey(string key) => StateOf(key) is { } node && node.IsKey;

    /// <inheritdoc/>
    public bool TryGetValue(string key, out TValue value)
    {
        if (StateOf(key) is not { IsKey: true } node)
        {
            // presumption: allow -- value is only meaningful when this returns true, the standard
            // TryGetValue out-parameter contract.
            value = default!;
            return false;
        }

        value = node.Value!;
        return true;
    }

    /// <inheritdoc/>
    public bool HasPrefix(string prefix)
    {
        ArgumentNullException.ThrowIfNull(prefix);

        if (prefix.Length == 0)
        {
            return Count > 0;
        }

        var node = _root;
        var position = 0;

        while (position < prefix.Length)
        {
            if (!node.Children.TryGetValue(prefix[position], out var edge))
            {
                return false;
            }

            var remaining = prefix.Length - position;

            if (remaining <= edge.Label.Length)
            {
                return prefix.AsSpan(position, remaining).SequenceEqual(edge.Label.AsSpan(0, remaining));
            }

            if (!prefix.AsSpan(position, edge.Label.Length).SequenceEqual(edge.Label.AsSpan()))
            {
                return false;
            }

            position += edge.Label.Length;
            node = edge.Target;
        }

        return true;
    }

    private Node? StateOf(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var node = _root;
        var position = 0;

        while (position < key.Length)
        {
            if (!node.Children.TryGetValue(key[position], out var edge))
            {
                return null;
            }

            var remaining = key.Length - position;

            if (remaining < edge.Label.Length
                || !key.AsSpan(position, edge.Label.Length).SequenceEqual(edge.Label.AsSpan()))
            {
                return null;
            }

            position += edge.Label.Length;
            node = edge.Target;
        }

        return node;
    }

    private static int CommonPrefixLength(string label, ReadOnlySpan<char> remaining)
    {
        var length = Math.Min(label.Length, remaining.Length);
        var common = 0;

        while (common < length && label[common] == remaining[common])
        {
            common++;
        }

        return common;
    }

    private sealed class Node
    {
        public Dictionary<char, Edge> Children { get; } = [];

        public bool IsKey { get; set; }

        public TValue? Value { get; set; }
    }

    private readonly record struct Edge(string Label, Node Target);
}
