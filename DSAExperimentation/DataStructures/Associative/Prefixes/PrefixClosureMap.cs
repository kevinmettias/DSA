using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.DataStructures.Associative.Prefixes;

// The problem-minimal prefix map (program S, rung 7; the answer an interview reaches first): the keys in one hash
// map and every prefix of every key in one hash set, so a prefix query is one hash of the prefix. A new key adds
// its prefixes from the longest down and stops at the first already present, since every shorter one is then
// present too. It spends memory quadratic in a key's length and hashes whole strings, where a trie shares every
// common prefix and walks a letter at a time.
/// <summary>A string map with prefix queries, every prefix of its keys held in one hash set.</summary>
/// <typeparam name="TValue">The value each key maps to.</typeparam>
public sealed class PrefixClosureMap<TValue> : IPrefixMap<TValue>
{
    private readonly Dictionary<string, TValue> _values = new(StringComparer.Ordinal);
    private readonly HashSet<string> _prefixes = new(StringComparer.Ordinal);

    /// <inheritdoc/>
    public int Count => _values.Count;

    /// <inheritdoc/>
    public void Set(string key, TValue value)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (_values.TryAdd(key, value))
        {
            AddPrefixesOf(key);
            return;
        }

        _values[key] = value;
    }

    /// <inheritdoc/>
    public bool HasKey(string key) => _values.ContainsKey(key);

    /// <inheritdoc/>
    public bool TryGetValue(string key, out TValue value)
    {
        if (_values.TryGetValue(key, out var found))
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
    public bool HasPrefix(string prefix) => _prefixes.Contains(prefix);

    // Every prefix of the key, the empty one included, from the longest down to the first already held.
    private void AddPrefixesOf(string key)
    {
        for (var length = key.Length; length >= 0 && _prefixes.Add(key[..length]); length--)
        {
        }
    }
}
