using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.DataStructures.Associative.Prefixes;

// A prefix map with no tree at all (program S; a dedicated arm of IPrefixMap): a sorted-array map over strings in
// ordinal order, composed rather than written again, with the one query it lacks - a prefix is present exactly
// when the first key at or after it begins with it. Contiguous and small, it pays for a sorted insert with a shift
// of every later key, O(n) a set against a trie's O(key).
/// <summary>A string map with prefix queries, its keys held sorted in one array.</summary>
/// <typeparam name="TValue">The value each key maps to.</typeparam>
public sealed class SortedPrefixMap<TValue> : IPrefixMap<TValue>
{
    private readonly SortedArrayMap<string, TValue> _map = new(StringComparer.Ordinal);

    /// <inheritdoc/>
    public int Count => _map.Count;

    /// <inheritdoc/>
    public void Set(string key, TValue value) => _map.Set(key, value);

    /// <inheritdoc/>
    public bool HasKey(string key) => _map.IndexOf(key) >= 0;

    /// <inheritdoc/>
    public bool TryGetValue(string key, out TValue value)
    {
        if (_map.TryGetValue(key, out var found))
        {
            value = found;
            return true;
        }

        // presumption: allow -- value is only meaningful when this returns true, the standard
        // TryGetValue out-parameter contract.
        value = default!;
        return false;
    }

    /// <inheritdoc/>
    public bool HasPrefix(string prefix)
    {
        var at = _map.IndexOf(prefix);

        if (at >= 0)
        {
            return true;
        }

        var next = ~at;

        return next < _map.Count && _map.KeyAt(next).StartsWith(prefix, StringComparison.Ordinal);
    }
}
