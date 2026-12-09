namespace DSAExperimentation.DataStructures.Capabilities.Prefixes;

// Any prefix map as a set (program S): a map to bool whose Add stores true, every other member the map's own,
// so the view holds one reference and walks nothing itself. A key is present when the map holds it, so the bool
// stored is never read. Generic in the map, so the trie under any child store, the edge-map trie, the sorted
// array and the prefix closure are each a prefix set through it - the set derived from the map, not written
// again for each.
/// <summary>A prefix map to bool seen as a set of its keys.</summary>
/// <typeparam name="TMap">The map that holds the keys.</typeparam>
/// <param name="keys">The map, read and written in place.</param>
public readonly struct PrefixMapAsPrefixSet<TMap>(TMap keys) : IPrefixSet
    where TMap : class, IPrefixMap<bool>
{
    /// <inheritdoc/>
    public int Count => keys.Count;

    /// <inheritdoc/>
    public void Add(string key) => keys.Set(key, true);

    /// <inheritdoc/>
    public bool HasKey(string key) => keys.HasKey(key);

    /// <inheritdoc/>
    public bool HasPrefix(string prefix) => keys.HasPrefix(prefix);
}
