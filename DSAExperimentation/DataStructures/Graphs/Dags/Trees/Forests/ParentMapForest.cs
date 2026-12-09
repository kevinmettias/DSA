using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The keyed forest hard-coded over its keys (program S; the dedicated arm of IKeyedDisjointSets): each key's parent
// and each root's size kept in dictionaries keyed by the keys themselves - no numbering, no index array, no
// IDisjointSets beneath - with union by size and path halving written in. The form an interview answer takes,
// where IndexedDisjointSets and KeyedDisjointSet number the keys once and partition integers.
/// <summary>Disjoint sets over keys, kept as a forest of parent links in dictionaries over the keys.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public sealed class ParentMapForest<TKey> : IKeyedDisjointSets<TKey>
    where TKey : notnull
{
    private readonly Dictionary<TKey, TKey> _parent;
    private readonly Dictionary<TKey, int> _size;

    /// <inheritdoc/>
    public int Count => _parent.Count;

    /// <summary>Makes each distinct key a set of its own.</summary>
    /// <param name="keys">The universe; a key given twice is one key.</param>
    public ParentMapForest(IEnumerable<TKey> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        _parent = [];
        _size = [];

        foreach (var key in keys)
        {
            if (_parent.TryAdd(key, key))
            {
                _size[key] = 1;
            }
        }
    }

    /// <inheritdoc/>
    public bool HasKey(TKey key) => _parent.ContainsKey(key);

    /// <inheritdoc/>
    public bool TryFind(TKey key, [MaybeNullWhen(false)] out TKey representative)
    {
        if (!_parent.ContainsKey(key))
        {
            representative = default;

            return false;
        }

        representative = RootOf(key);

        return true;
    }

    /// <inheritdoc/>
    public bool TryUnion(TKey first, TKey second)
    {
        if (!_parent.ContainsKey(first) || !_parent.ContainsKey(second))
        {
            return false;
        }

        Link(RootOf(first), RootOf(second));

        return true;
    }

    // The smaller tree goes under the larger root; two keys of one tree change nothing.
    private void Link(TKey firstRoot, TKey secondRoot)
    {
        if (_parent.Comparer.Equals(firstRoot, secondRoot))
        {
            return;
        }

        if (_size[firstRoot] >= _size[secondRoot])
        {
            Attach(secondRoot, firstRoot);
        }
        else
        {
            Attach(firstRoot, secondRoot);
        }
    }

    // One root's tree goes under the other's, whose size grows by it.
    private void Attach(TKey smaller, TKey larger)
    {
        _parent[smaller] = larger;
        _size[larger] += _size[smaller];
        _size.Remove(smaller);
    }

    /// <inheritdoc/>
    public bool IsConnected(TKey first, TKey second) =>
        _parent.ContainsKey(first) && _parent.ContainsKey(second) && _parent.Comparer.Equals(RootOf(first), RootOf(second));

    // Path halving: every key on the way up is pointed at its grandparent, and the walk steps to it.
    private TKey RootOf(TKey key)
    {
        var current = key;
        var parent = _parent[current];

        while (!_parent.Comparer.Equals(parent, current))
        {
            var grandparent = _parent[parent];
            _parent[current] = grandparent;
            current = grandparent;
            parent = _parent[current];
        }

        return current;
    }
}
