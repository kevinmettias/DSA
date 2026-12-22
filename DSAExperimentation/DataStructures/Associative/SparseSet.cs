using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.DataStructures.Associative;

/// <summary>A sparse set storing members in a dense array with a sparse key-to-position index.</summary>
/// <typeparam name="TKey">The member key type.</typeparam>
public sealed class SparseSet<TKey> : IPropertySet<TKey>
    where TKey : notnull
{
    private readonly Dictionary<TKey, int> _positions = [];
    private readonly List<TKey> _dense = [];

    /// <summary>The number of members.</summary>
    public int Count => _dense.Count;

    /// <summary>The member at a dense position.</summary>
    /// <param name="index">The dense position.</param>
    /// <returns>The member.</returns>
    public TKey At(int index) => _dense[index];

    /// <inheritdoc/>
    public bool Contains(TKey key) => _positions.ContainsKey(key);

    /// <inheritdoc/>
    public bool Add(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_positions.ContainsKey(key))
        {
            return false;
        }

        _positions[key] = _dense.Count;
        _dense.Add(key);
        return true;
    }

    /// <inheritdoc/>
    public bool Remove(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (!_positions.TryGetValue(key, out var position))
        {
            return false;
        }

        var last = _dense[^1];
        _dense[position] = last;
        _positions[last] = position;
        _dense.RemoveAt(_dense.Count - 1);
        _positions.Remove(key);
        return true;
    }

    /// <inheritdoc/>
    public void Clear()
    {
        _positions.Clear();
        _dense.Clear();
    }
}

/// <summary>A robin-hood open-addressing hash map implementing the existing map operations.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public sealed class RobinHoodMap<TKey, TValue>
    where TKey : notnull
{
    private Entry?[] _entries = new Entry?[8];
    private int _count;

    /// <summary>The number of entries.</summary>
    public int Count => _count;

    /// <summary>Sets a key's value.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    public void Set(TKey key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        if ((_count + 1) * 10 >= _entries.Length * 7)
        {
            Resize();
        }

        Insert(new Entry(key, key.GetHashCode(), value, 0));
    }

    /// <summary>Reads a key's value.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value when present.</param>
    /// <returns>True when present.</returns>
    public bool TryGetValue(TKey key, out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        var hash = key.GetHashCode();
        var index = (int)((uint)hash % (uint)_entries.Length);
        var distance = 0;

        while (_entries[index] is { } entry)
        {
            if (distance > entry.Distance)
            {
                break;
            }

            if (entry.Hash == hash && EqualityComparer<TKey>.Default.Equals(entry.Key, key))
            {
                value = entry.Value;
                return true;
            }

            index = (index + 1) % _entries.Length;
            distance++;
        }

        value = default!;
        return false;
    }

    /// <summary>Removes a key.</summary>
    /// <param name="key">The key.</param>
    /// <returns>True when removed.</returns>
    public bool TryRemove(TKey key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var hash = key.GetHashCode();
        var index = (int)((uint)hash % (uint)_entries.Length);
        var distance = 0;

        while (_entries[index] is { } entry)
        {
            if (entry.Hash == hash && EqualityComparer<TKey>.Default.Equals(entry.Key, key))
            {
                _entries[index] = null;
                _count--;
                return true;
            }

            if (distance > entry.Distance)
            {
                break;
            }

            index = (index + 1) % _entries.Length;
            distance++;
        }

        return false;
    }

    /// <summary>Clears the map.</summary>
    public void Clear()
    {
        _entries = new Entry?[8];
        _count = 0;
    }

    private void Insert(Entry incoming)
    {
        var index = (int)((uint)incoming.Hash % (uint)_entries.Length);
        var current = incoming;

        while (_entries[index] is { } existing)
        {
            if (existing.Hash == current.Hash && EqualityComparer<TKey>.Default.Equals(existing.Key, current.Key))
            {
                _entries[index] = existing with { Value = current.Value };
                return;
            }

            if (current.Distance > existing.Distance)
            {
                _entries[index] = current;
                current = existing;
            }

            current = current with { Distance = current.Distance + 1 };
            index = (index + 1) % _entries.Length;
        }

        _entries[index] = current;
        _count++;
    }

    private void Resize()
    {
        var old = _entries;
        _entries = new Entry?[old.Length * 2];
        _count = 0;

        foreach (var entry in old)
        {
            if (entry is not null)
            {
                Insert(entry with { Distance = 0 });
            }
        }
    }

    private sealed record Entry(TKey Key, int Hash, TValue Value, int Distance);
}
