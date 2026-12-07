namespace DSAExperimentation.DataStructures.Associative;

// The live view beside HashMap's snapshots: a walk over the entries the map holds when the walk reaches
// them, with no copy and no allocation - the view and its enumerator are ref structs over the map's own
// storage, walked by foreach's pattern, never boxed into an IEnumerable.
//
// Its lifetime, stated because a live view is only as good as the rule for when it may be read:
// - The view itself never goes stale: taken, then walked after the map changes, it walks the map as it
//   then is. Being a ref struct, it cannot be kept on the heap, captured or held across an await.
// - A walk lasts until the map's keys change. Adding a key (which may regrow the storage) or removing
//   one ends it: the next step throws InvalidOperationException rather than visit a slot that moved or
//   was freed, by the storage's version stamp, as Dictionary's enumerator does.
// - Replacing the value under a key already present changes no key, so the walk goes on and reads the
//   new value if it has not yet passed that entry.
// The snapshots (Keys, Values) stay for a caller that changes the map while it walks, or keeps what it
// read.
/// <summary>A live, allocation-free view of a hash map's entries, valid for a walk until the map's keys change.</summary>
/// <typeparam name="TKey">The map's key type.</typeparam>
/// <typeparam name="TValue">The map's value type.</typeparam>
public readonly ref struct HashMapLiveEntries<TKey, TValue>
{
    private readonly HashMapStorage<TKey, TValue>? _storage;

    internal HashMapLiveEntries(HashMapStorage<TKey, TValue> storage) => _storage = storage;

    /// <summary>Starts a walk over the entries the map holds, in its storage's order.</summary>
    /// <returns>An enumerator that ends the walk if a key is added or removed before it finishes.</returns>
    public HashMapLiveEntriesEnumerator<TKey, TValue> GetEnumerator() => new(_storage);
}
