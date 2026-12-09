using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.DataStructures.Capabilities.Partitions;

// The partition-maintenance question over keys (program S): a universe of keys fixed when the sets are built,
// split into disjoint sets that only ever merge, asked about by key rather than by a dense index. Its
// implementations run from the general - any IDisjointSets behind any property map numbering the keys - through
// the hard-coded composition of a hash map and DisjointSet, to a forest kept in dictionaries over the keys
// themselves and member lists merged smaller into larger.
//
// Laws: IDisjointSets' laws, read by key; a key outside the universe is answered, not refused - HasKey says no,
// TryFind and TryUnion return false and change nothing, and IsConnected is false - because a keyed caller meets
// keys it has not seen (a variable no equation names, an edge leaving the vertex set). A key given twice at
// construction is one key.
/// <summary>Disjoint sets over a fixed universe of keys, merged by union and read by key.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public interface IKeyedDisjointSets<TKey>
{
    /// <summary>The number of distinct keys in the universe.</summary>
    int Count { get; }

    /// <summary>Whether a key is in the universe.</summary>
    /// <param name="key">The key.</param>
    /// <returns>Whether the key is in the universe.</returns>
    bool HasKey(TKey key);

    /// <summary>Finds the key that represents a key's set.</summary>
    /// <param name="key">The key.</param>
    /// <param name="representative">The set's representative, when the key is in the universe.</param>
    /// <returns>Whether the key is in the universe.</returns>
    bool TryFind(TKey key, [MaybeNullWhen(false)] out TKey representative);

    /// <summary>Merges the sets of two keys.</summary>
    /// <param name="first">One key.</param>
    /// <param name="second">The other key.</param>
    /// <returns>Whether both keys are in the universe; when either is not, nothing changes.</returns>
    bool TryUnion(TKey first, TKey second);

    /// <summary>Whether two keys are in one set.</summary>
    /// <param name="first">One key.</param>
    /// <param name="second">The other key.</param>
    /// <returns>Whether both keys are in the universe and in one set.</returns>
    bool IsConnected(TKey first, TKey second);
}
