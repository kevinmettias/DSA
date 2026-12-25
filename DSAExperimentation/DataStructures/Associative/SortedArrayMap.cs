using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.DataStructures.Associative;

// A map with no hashing and no tree (program S; the ordered, contiguous arm of IPropertyMap): the keys kept in
// order in one array beside their values, a lookup one binary search, a set an insert that shifts every later
// key. It needs an order rather than a hash, keeps its keys sorted for any reader that wants them, and is what a
// prefix map over strings composes (SortedPrefixMap), reading a key by its position.
/// <summary>A map whose keys are held sorted in one array beside their values.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class SortedArrayMap<TKey, TValue> : IPropertyMap<TKey, TValue>
    where TKey : notnull
{
    private readonly List<TKey> _keys = [];
    private readonly List<TValue> _values = [];
    private readonly IComparer<TKey> _comparer;

    /// <summary>The number of keys.</summary>
    public int Count => _keys.Count;

    /// <summary>Creates an empty map ordered by the keys' default comparer.</summary>
    public SortedArrayMap()
        : this(Comparer<TKey>.Default)
    {
    }

    /// <summary>Creates an empty map ordered by a comparer.</summary>
    /// <param name="comparer">The order of the keys.</param>
    public SortedArrayMap(IComparer<TKey> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        _comparer = comparer;
    }

    /// <inheritdoc/>
    public void Set(TKey key, TValue value)
    {
        var at = IndexOf(key);

        if (at >= 0)
        {
            _values[at] = value;
            return;
        }

        _keys.Insert(~at, key);
        _values.Insert(~at, value);
    }

    /// <inheritdoc/>
    public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        var at = IndexOf(key);
        value = default;

        if (at < 0)
        {
            return false;
        }

        value = _values[at];
        return true;
    }

    /// <inheritdoc/>
    public void Clear()
    {
        _keys.Clear();
        _values.Clear();
    }

    /// <summary>A key's position in order, or the complement of where it would be inserted.</summary>
    /// <param name="key">The key.</param>
    /// <returns>Its index when present; otherwise the bitwise complement of its insertion point.</returns>
    public int IndexOf(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);

        // The library's own search, as SortedArraySet's is (program Y, proof F): one family, one bisection. The
        // lower bound is the insertion point, and a key is present when the key at that bound compares equal, so
        // the complement convention this method documents is unchanged.
        var at = BinarySearch.LowerBound<TKey, ListIndexedSequence<TKey>>(new(_keys), key, _comparer);

        return at < _keys.Count && _comparer.Compare(_keys[at], key) == 0 ? at : ~at;
    }

    /// <summary>The key at a position in order.</summary>
    /// <param name="index">The position, from 0 to Count - 1.</param>
    /// <returns>The key.</returns>
    public TKey KeyAt(int index) => _keys[index];
}
