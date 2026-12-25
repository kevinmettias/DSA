namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Search;

/// <summary>A small-order B-tree map with ordered range queries.</summary>
/// <typeparam name="TKey">The comparable key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class BTreeMap<TKey, TValue>
    where TKey : IComparable<TKey>
{
    private readonly int _minimumDegree;
    private Node? _root;

    /// <summary>Builds a B-tree with minimum degree at least two.</summary>
    /// <param name="minimumDegree">The minimum degree t (each non-root node holds t-1..2t-1 keys).</param>
    public BTreeMap(int minimumDegree = 3)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minimumDegree, 2);
        _minimumDegree = minimumDegree;
    }

    /// <summary>The number of entries.</summary>
    public int Count { get; private set; }

    /// <summary>The maximum key count found in any node.</summary>
    public int MaximumKeysInNode => MaximumKeys(_root);

    /// <summary>Looks up a key.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value when found.</param>
    /// <returns>True when present.</returns>
    public bool TryGetValue(TKey key, out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        return TryGet(_root, key, out value);
    }

    /// <summary>Inserts or replaces a key.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    public void Set(TKey key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_root is null)
        {
            _root = new Node(true);
            _root.Keys.Add(key);
            _root.Values.Add(value);
            Count++;
            return;
        }

        if (_root.Keys.Count == (2 * _minimumDegree) - 1)
        {
            var newRoot = new Node(false) { Children = [_root] };
            SplitChild(newRoot, 0);
            _root = newRoot;
        }

        if (!InsertNonFull(_root, key, value))
        {
            return;
        }

        Count++;
    }

    /// <summary>Returns all entries whose keys lie in [lower, upper] in sorted key order.</summary>
    /// <param name="lower">The inclusive lower key bound.</param>
    /// <param name="upper">The inclusive upper key bound.</param>
    /// <returns>The matching pairs.</returns>
    public IReadOnlyList<(TKey Key, TValue Value)> Range(TKey lower, TKey upper)
    {
        var result = new List<(TKey Key, TValue Value)>();
        Collect(_root, lower, upper, result);
        return result;
    }

    private bool InsertNonFull(Node node, TKey key, TValue value)
    {
        var index = node.Keys.Count - 1;

        if (node.IsLeaf)
        {
            while (index >= 0 && key.CompareTo(node.Keys[index]) < 0)
            {
                index--;
            }

            if (index >= 0 && key.CompareTo(node.Keys[index]) == 0)
            {
                node.Values[index] = value;
                return false;
            }

            node.Keys.Insert(index + 1, key);
            node.Values.Insert(index + 1, value);
            return true;
        }

        while (index >= 0 && key.CompareTo(node.Keys[index]) < 0)
        {
            index--;
        }

        if (index >= 0 && key.CompareTo(node.Keys[index]) == 0)
        {
            node.Values[index] = value;
            return false;
        }

        var childIndex = index + 1;

        if (node.Children[childIndex].Keys.Count == (2 * _minimumDegree) - 1)
        {
            SplitChild(node, childIndex);

            if (key.CompareTo(node.Keys[childIndex]) > 0)
            {
                childIndex++;
            }
            else if (key.CompareTo(node.Keys[childIndex]) == 0)
            {
                node.Values[childIndex] = value;
                return false;
            }
        }

        return InsertNonFull(node.Children[childIndex], key, value);
    }

    private void SplitChild(Node parent, int index)
    {
        var child = parent.Children[index];
        var right = new Node(child.IsLeaf);
        var middle = _minimumDegree - 1;
        var promotedKey = child.Keys[middle];
        var promotedValue = child.Values[middle];
        right.Keys.AddRange(child.Keys.Skip(middle + 1));
        right.Values.AddRange(child.Values.Skip(middle + 1));

        if (!child.IsLeaf)
        {
            right.Children.AddRange(child.Children.Skip(_minimumDegree));
            child.Children.RemoveRange(_minimumDegree, child.Children.Count - _minimumDegree);
        }

        child.Keys.RemoveRange(middle, child.Keys.Count - middle);
        child.Values.RemoveRange(middle, child.Values.Count - middle);
        parent.Keys.Insert(index, promotedKey);
        parent.Values.Insert(index, promotedValue);
        parent.Children.Insert(index + 1, right);
    }

    private static bool TryGet(Node? node, TKey key, out TValue value)
    {
        if (node is null)
        {
            value = default!;
            return false;
        }

        var index = 0;

        while (index < node.Keys.Count && key.CompareTo(node.Keys[index]) > 0)
        {
            index++;
        }

        if (index < node.Keys.Count && key.CompareTo(node.Keys[index]) == 0)
        {
            value = node.Values[index];
            return true;
        }

        return node.IsLeaf ? Fail(out value) : TryGet(node.Children[index], key, out value);
    }

    private static bool Fail(out TValue value)
    {
        value = default!;
        return false;
    }

    private static void Collect(Node? node, TKey lower, TKey upper, List<(TKey Key, TValue Value)> result)
    {
        if (node is null)
        {
            return;
        }

        for (var index = 0; index < node.Keys.Count; index++)
        {
            if (!node.IsLeaf)
            {
                Collect(node.Children[index], lower, upper, result);
            }

            if (node.Keys[index].CompareTo(lower) >= 0 && node.Keys[index].CompareTo(upper) <= 0)
            {
                result.Add((node.Keys[index], node.Values[index]));
            }
        }

        if (!node.IsLeaf)
        {
            Collect(node.Children[^1], lower, upper, result);
        }
    }

    private static int MaximumKeys(Node? node) =>
        node is null ? 0 : Math.Max(node.Keys.Count, node.Children.Select(MaximumKeys).DefaultIfEmpty(0).Max());

    private sealed class Node(bool isLeaf)
    {
        public bool IsLeaf { get; } = isLeaf;

        public List<TKey> Keys { get; } = [];

        public List<TValue> Values { get; } = [];

        public List<Node> Children { get; set; } = [];
    }
}
