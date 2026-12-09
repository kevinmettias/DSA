using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.DataStructures.Associative;

// The problem-minimal map (program S, rung 7): every entry in one list, found by scanning it with the keys'
// equality. No hash, no order, no structure at all - O(n) a lookup, which a handful of keys never notices and
// which a hash map's hashing and indirection can lose to at that size; the benchmarks run it at small sizes for
// that reason.
/// <summary>A map held as one list of entries, found by a linear scan.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class AssociationList<TKey, TValue> : IPropertyMap<TKey, TValue>
    where TKey : notnull
{
    private readonly List<(TKey Key, TValue Value)> _entries = [];
    private readonly IEqualityComparer<TKey> _comparer;

    /// <summary>The number of keys.</summary>
    public int Count => _entries.Count;

    /// <summary>Creates an empty map comparing keys by their default equality.</summary>
    public AssociationList()
        : this(EqualityComparer<TKey>.Default)
    {
    }

    /// <summary>Creates an empty map comparing keys by an equality comparer.</summary>
    /// <param name="comparer">The keys' equality.</param>
    public AssociationList(IEqualityComparer<TKey> comparer)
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
            _entries[at] = (key, value);
            return;
        }

        _entries.Add((key, value));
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

        value = _entries[at].Value;
        return true;
    }

    /// <inheritdoc/>
    public void Clear() => _entries.Clear();

    private int IndexOf(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);

        for (var index = 0; index < _entries.Count; index++)
        {
            if (_comparer.Equals(_entries[index].Key, key))
            {
                return index;
            }
        }

        return -1;
    }
}
