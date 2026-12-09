using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Capabilities.Properties;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The general keyed partition (program S; the injected arm of IKeyedDisjointSets): the keys numbered 0 to Count - 1
// by any property map and the numbers partitioned by any IDisjointSets, both type arguments - so every
// disjoint-sets arm, from the reachability partition to the hard-coded DisjointSet, and every map, from hashing to
// a scanned list, answers keyed questions without a keyed implementation of its own. KeyedDisjointSet is its
// specialization over the chained hash map and DisjointSet.
/// <summary>Disjoint sets over keys, numbered by any property map and partitioned by any disjoint sets.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TIndex">The map numbering the keys.</typeparam>
/// <typeparam name="TSets">The disjoint sets over the numbers.</typeparam>
public sealed class IndexedDisjointSets<TKey, TIndex, TSets> : IKeyedDisjointSets<TKey>
    where TKey : notnull
    where TIndex : IPropertyMap<TKey, int>
    where TSets : IDisjointSets
{
    private readonly TIndex _index;
    private readonly TKey[] _keys;
    private readonly TSets _sets;

    /// <inheritdoc/>
    public int Count => _keys.Length;

    /// <summary>Numbers each distinct key in an empty map and builds the disjoint sets over the numbers.</summary>
    /// <param name="keys">The universe; a key given twice is one key.</param>
    /// <param name="index">An empty map, which comes to number the keys.</param>
    /// <param name="buildSets">Builds disjoint sets over a count of elements.</param>
    public IndexedDisjointSets(IEnumerable<TKey> keys, TIndex index, Func<int, TSets> buildSets)
    {
        ArgumentNullException.ThrowIfNull(keys);
        ArgumentNullException.ThrowIfNull(buildSets);
        var numbered = new List<TKey>();

        foreach (var key in keys)
        {
            if (!index.TryGetValue(key, out _))
            {
                index.Set(key, numbered.Count);
                numbered.Add(key);
            }
        }

        _index = index;
        _keys = [.. numbered];
        _sets = buildSets(_keys.Length);
    }

    /// <inheritdoc/>
    public bool HasKey(TKey key) => _index.TryGetValue(key, out _);

    /// <inheritdoc/>
    public bool TryFind(TKey key, [MaybeNullWhen(false)] out TKey representative)
    {
        if (!_index.TryGetValue(key, out var element))
        {
            representative = default;

            return false;
        }

        representative = _keys[_sets.Find(element)];

        return true;
    }

    /// <inheritdoc/>
    public bool TryUnion(TKey first, TKey second)
    {
        if (!_index.TryGetValue(first, out var firstElement) || !_index.TryGetValue(second, out var secondElement))
        {
            return false;
        }

        _sets.Union(firstElement, secondElement);

        return true;
    }

    /// <inheritdoc/>
    public bool IsConnected(TKey first, TKey second) =>
        _index.TryGetValue(first, out var firstElement) && _index.TryGetValue(second, out var secondElement) && _sets.IsConnected(firstElement, secondElement);
}
