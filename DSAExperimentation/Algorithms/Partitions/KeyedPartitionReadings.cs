using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.Algorithms.Partitions;

// The consumer the keyed disjoint-sets contract is written for (program S): sentence similarity (LC 737), where
// similarity is the equivalence the given word pairs generate - written once against IKeyedDisjointSets and run
// unchanged over the indexed partition under any map and any disjoint sets, the hash-map composition, the forest in
// dictionaries and the member lists. A word no pair names is similar only to itself, which is why the contract
// answers an unknown key rather than refusing it.
/// <summary>Readings of a keyed partition that rely on the keyed disjoint-sets contract alone.</summary>
public static class KeyedPartitionReadings
{
    /// <summary>Whether two sentences are similar word for word, under the equivalence the pairs generate.</summary>
    /// <typeparam name="TSets">The keyed disjoint sets, over at least every word the pairs name.</typeparam>
    /// <typeparam name="TKey">The word type.</typeparam>
    /// <param name="similar">The sets, which the pairs merge.</param>
    /// <param name="pairs">The similar pairs.</param>
    /// <param name="first">One sentence.</param>
    /// <param name="second">The other sentence.</param>
    /// <returns>Whether the sentences have one length and each position's words are equal or similar.</returns>
    public static bool IsSimilar<TSets, TKey>(TSets similar, IEnumerable<(TKey First, TKey Second)> pairs, IReadOnlyList<TKey> first, IReadOnlyList<TKey> second)
        where TSets : IKeyedDisjointSets<TKey>
    {
        ArgumentNullException.ThrowIfNull(pairs);
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        foreach (var (one, other) in pairs)
        {
            similar.TryUnion(one, other);
        }

        return first.Count == second.Count && first.Zip(second).All(words => IsSimilarWordPair(similar, words.First, words.Second));
    }

    // Equal words are similar whether or not any pair names them.
    private static bool IsSimilarWordPair<TSets, TKey>(TSets similar, TKey one, TKey other)
        where TSets : IKeyedDisjointSets<TKey> =>
        EqualityComparer<TKey>.Default.Equals(one, other) || similar.IsConnected(one, other);
}
