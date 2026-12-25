using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;

/// <summary>A Fibonacci heap with node handles, O(1) decrease-key and instrumented structural operations.</summary>
/// <typeparam name="TKey">The comparable key type.</typeparam>
/// <typeparam name="TValue">The value stored with a key.</typeparam>
public sealed class FibonacciHeap<TKey, TValue>
    where TKey : IComparable<TKey>
{
    /// <summary>A heap node handle returned by Add.</summary>
    public sealed class Node
    {
        internal Node(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        /// <summary>The node's current key.</summary>
        public TKey Key { get; internal set; }

        /// <summary>The node's value.</summary>
        public TValue Value { get; }

        internal int Degree { get; set; }

        internal bool Marked { get; set; }

        internal Node? Parent { get; set; }

        internal FibonacciHeap<TKey, TValue>? Heap { get; set; }

        internal List<Node> Children { get; } = [];
    }

    private readonly List<Node> _roots = [];
    private Node? _minimum;

    /// <summary>The number of nodes in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>The cumulative number of child links made during consolidations.</summary>
    public int LinkCount { get; internal set; }

    /// <summary>The cumulative number of cut operations made by decrease-key.</summary>
    public int CutCount { get; internal set; }

    /// <summary>Adds a key-value pair and returns its node handle.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    /// <returns>The node handle for later decrease-key.</returns>
    public Node Add(TKey key, TValue value)
    {
        var node = new Node(key, value) { Heap = this };
        _roots.Add(node);

        if (_minimum is null || node.Key.CompareTo(_minimum.Key) < 0)
        {
            _minimum = node;
        }

        Count++;
        return node;
    }

    /// <summary>Lowers a node's key in place.</summary>
    /// <param name="node">The node handle.</param>
    /// <param name="newKey">The smaller key.</param>
    /// <exception cref="ArgumentException">The key is larger, or the node is in another heap or was extracted.</exception>
    public void DecreaseKey(Node node, TKey newKey)
    {
        ArgumentNullException.ThrowIfNull(node);

        if (node.Heap != this)
        {
            throw new ArgumentException("The node is not in this heap.", nameof(node));
        }

        if (newKey.CompareTo(node.Key) > 0)
        {
            throw new ArgumentException("A Fibonacci heap only lowers keys.", nameof(newKey));
        }

        node.Key = newKey;
        var parent = node.Parent;

        if (parent is not null && node.Key.CompareTo(parent.Key) < 0)
        {
            Cut(node);
            CascadingCut(parent);
        }

        if (_minimum is null || node.Key.CompareTo(_minimum.Key) < 0)
        {
            _minimum = node;
        }
    }

    /// <summary>Extracts the minimum key-value pair.</summary>
    /// <param name="key">The minimum key.</param>
    /// <param name="value">The associated value.</param>
    /// <returns>True when an element existed.</returns>
    public bool TryExtractMin(out TKey key, out TValue value)
    {
        if (_minimum is null)
        {
            key = default!;
            value = default!;
            return false;
        }

        var minimum = _minimum;
        _roots.Remove(minimum);

        foreach (var child in minimum.Children)
        {
            child.Parent = null;
            child.Marked = false;
            _roots.Add(child);
        }

        minimum.Children.Clear();
        minimum.Degree = 0;
        minimum.Heap = null;
        Count--;

        if (_roots.Count == 0)
        {
            _minimum = null;
        }
        else
        {
            Consolidate();
        }

        key = minimum.Key;
        value = minimum.Value;
        return true;
    }

    private void Cut(Node node)
    {
        var parent = node.Parent!;
        parent.Children.Remove(node);
        parent.Degree--;
        node.Parent = null;
        node.Marked = false;
        _roots.Add(node);
        CutCount++;
    }

    // A node below another may lose one child, which marks it; at the second it is cut off itself, and the node above it
    // has then lost a child in turn. The node above is read first, since a cut forgets it.
    private void CascadingCut(Node node)
    {
        while (node.Parent is { } above)
        {
            if (!node.Marked)
            {
                node.Marked = true;
                return;
            }

            Cut(node);
            node = above;
        }
    }

    private void Consolidate()
    {
        var byDegree = new Dictionary<int, Node>();

        foreach (var root in _roots.ToArray())
        {
            var current = root;

            while (byDegree.TryGetValue(current.Degree, out var other))
            {
                if (current.Key.CompareTo(other.Key) > 0)
                {
                    (current, other) = (other, current);
                }

                byDegree.Remove(current.Degree);
                other.Parent = current;
                current.Children.Add(other);
                current.Degree++;
                LinkCount++;
            }

            byDegree[current.Degree] = current;
        }

        _roots.Clear();
        _roots.AddRange(byDegree.Values);
        _minimum = _roots.MinBy(node => node.Key)!;
    }
}
