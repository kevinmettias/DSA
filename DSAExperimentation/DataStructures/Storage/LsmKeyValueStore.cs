using DSAExperimentation.DataStructures.Associative.Probabilistic;
using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.DataStructures.Storage;

/// <summary>A small LSM-tree key-value store with a sorted memtable and sorted runs.</summary>
/// <typeparam name="TValue">The stored value type.</typeparam>
public sealed class LsmKeyValueStore<TValue>
{
    private readonly SortedDictionary<string, Entry> _memtable = new(StringComparer.Ordinal);
    private readonly List<Run> _runs = [];
    private readonly int _flushThreshold;

    /// <summary>Builds an LSM store with the given memtable flush threshold.</summary>
    /// <param name="flushThreshold">The memtable entry count that triggers a flush.</param>
    public LsmKeyValueStore(int flushThreshold = 4)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(flushThreshold);
        _flushThreshold = flushThreshold;
    }

    /// <summary>The number of live runs.</summary>
    public int RunCount => _runs.Count;

    /// <summary>Sets a key, flushing the memtable when it reaches its threshold.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    public void Set(string key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);
        _memtable[key] = new Entry(value, false);

        if (_memtable.Count >= _flushThreshold)
        {
            Flush();
        }
    }

    /// <summary>Deletes a key by writing a tombstone.</summary>
    /// <param name="key">The key.</param>
    public void Delete(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        _memtable[key] = new Entry(default!, true);

        if (_memtable.Count >= _flushThreshold)
        {
            Flush();
        }
    }

    /// <summary>Flushes the memtable into a new immutable sorted run.</summary>
    public void Flush()
    {
        if (_memtable.Count == 0)
        {
            return;
        }

        var entries = _memtable.ToArray();
        var bloom = new BloomFilter<string>(Math.Max(64, entries.Length * 8), 3);

        foreach (var entry in entries)
        {
            bloom.Add(entry.Key);
        }

        _runs.Insert(0, new Run(entries, bloom));
        _memtable.Clear();
    }

    /// <summary>Looks up a key, checking newest runs first and using their bloom filters.</summary>
    /// <param name="key">The key.</param>
    /// <param name="value">The value when live.</param>
    /// <returns>True when the key exists without a tombstone.</returns>
    public bool TryGet(string key, out TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_memtable.TryGetValue(key, out var memtableEntry))
        {
            if (memtableEntry.Deleted)
            {
                value = default!;
                return false;
            }

            value = memtableEntry.Value;
            return true;
        }

        foreach (var run in _runs)
        {
            if (!run.Bloom.MightContain(key))
            {
                continue;
            }

            if (run.Lookup(key, out var runEntry))
            {
                if (runEntry.Deleted)
                {
                    value = default!;
                    return false;
                }

                value = runEntry.Value;
                return true;
            }
        }

        value = default!;
        return false;
    }

    /// <summary>Compacts all runs by k-way merge keeping the newest value for each key.</summary>
    public void Compact()
    {
        if (_runs.Count == 0)
        {
            return;
        }

        var merged = new SortedDictionary<string, Entry>(StringComparer.Ordinal);
        var oldestFirst = Enumerable.Reverse(_runs);

        foreach (var run in oldestFirst)
        {
            foreach (var entry in run.Entries)
            {
                merged[entry.Key] = entry.Value;
            }
        }

        var entries = merged.Where(entry => !entry.Value.Deleted).ToArray();
        _runs.Clear();

        if (entries.Length > 0)
        {
            var bloom = new BloomFilter<string>(Math.Max(64, entries.Length * 8), 3);

            foreach (var entry in entries)
            {
                bloom.Add(entry.Key);
            }

            _runs.Add(new Run(entries, bloom));
        }
    }

    /// <summary>Scans live keys in a bounded range in sorted order.</summary>
    /// <param name="lower">The inclusive lower key.</param>
    /// <param name="upper">The inclusive upper key.</param>
    /// <returns>The live entries in key order.</returns>
    public IReadOnlyList<(string Key, TValue Value)> Range(string lower, string upper)
    {
        var merged = new SortedDictionary<string, Entry>(StringComparer.Ordinal);
        merged[lower] = merged.TryGetValue(lower, out var lowerValue) ? lowerValue : default;

        foreach (var entry in _memtable)
        {
            merged[entry.Key] = entry.Value;
        }

        var result = new List<(string Key, TValue Value)>();
        var keys = merged.Keys.Concat(_runs.SelectMany(run => run.Entries.Select(entry => entry.Key))).Distinct().Order(StringComparer.Ordinal);

        foreach (var key in keys)
        {
            if (string.CompareOrdinal(key, lower) < 0 || string.CompareOrdinal(key, upper) > 0)
            {
                continue;
            }

            if (TryGet(key, out var value))
            {
                result.Add((key, value));
            }
        }

        return result;
    }

    private readonly record struct Entry(TValue Value, bool Deleted);

    private sealed class Run(KeyValuePair<string, Entry>[] entries, BloomFilter<string> bloom)
    {
        public KeyValuePair<string, Entry>[] Entries { get; } = entries;

        public BloomFilter<string> Bloom { get; } = bloom;

        public bool Lookup(string key, out Entry value)
        {
            foreach (var entry in Entries)
            {
                var order = string.CompareOrdinal(key, entry.Key);

                if (order == 0)
                {
                    value = entry.Value;
                    return true;
                }

                if (order < 0)
                {
                    break;
                }
            }

            value = default;
            return false;
        }
    }
}
