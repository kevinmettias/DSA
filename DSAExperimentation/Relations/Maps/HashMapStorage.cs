using DSAExperimentation.Products.Sequences.Arrays;

namespace DSAExperimentation.Relations.Maps;

// Raw bucket/entry mechanics only - no comparer, no equality logic. HashMap owns the
// comparer-dependent chain walks (TryUpdateExisting/FindEntryIndex/Remove); this type
// owns everything that doesn't need to compare keys: bucket indexing, the free list,
// and growing. Separate chaining: each bucket holds the index of its chain's first
// entry (or -1), and each entry's Next links to the next entry in the same bucket's
// chain (or -1 at the chain's end). Removal doesn't shift or tombstone anything - the
// freed slot is pushed onto a free list (_freeListHead) and the next Insert reuses it
// before growing the entries array, the same technique .NET's own
// Dictionary<TKey,TValue> uses.
internal sealed class HashMapStorage<TKey, TValue>
{
    private const double MaxLoadFactor = 0.75;

    private const string KeysChangedMessage =
        "The map's keys changed during the walk; a live view's walk lasts only until a key is added or removed.";

    private int[] _buckets = CreateEmptyBuckets(ArrayGrowth.InitialCapacity);
    private HashMapEntry<TKey, TValue>[] _entries = new HashMapEntry<TKey, TValue>[ArrayGrowth.InitialCapacity];
    private int _entryCount;
    private int _freeListHead = -1;
    private int _freeCount;

    // Moves on whenever a key is added or removed - never when a value is replaced in place - so a live
    // walk (HashMapLiveEntriesEnumerator) can tell that the slots it reads may have moved or been freed.
    private int _version;

    public int Count => _entryCount - _freeCount;

    public int Version => _version;

    public int BucketCount => _buckets.Length;

    public int BucketIndexFor(int hashCode) => hashCode % _buckets.Length;

    public int BucketHead(int bucketIndex) => _buckets[bucketIndex];

    public HashMapEntry<TKey, TValue> Entry(int index) => _entries[index];

    public void SetEntryValue(int index, TValue value) => _entries[index] = _entries[index] with { Value = value };

    // Eager, not a yield-based iterator: a lazy walk over _buckets/_entries would
    // silently desync if Grow() reassigns those arrays mid-enumeration, and this type
    // has no version counter to catch that the way Dictionary<TKey,TValue> does. Walks
    // bucket chains, not entry indices in order - the same shape Grow() already uses -
    // because a freed slot is only reachable through the free list, never through a
    // bucket chain, so an index-order scan would wrongly include stale slots. Needs no
    // comparer at any step, unlike HashMap's own chain walks (TryUpdateExisting/
    // FindEntryIndex), whose termination condition is fused to _comparer.Equals - the
    // discriminator §14.2 states for the Storage/Operations split.
    public IReadOnlyList<HashMapEntry<TKey, TValue>> SnapshotEntries()
    {
        var result = new List<HashMapEntry<TKey, TValue>>(Count);

        foreach (var bucketHead in _buckets)
        {
            for (var i = bucketHead; i >= 0; i = _entries[i].Next)
            {
                result.Add(_entries[i]);
            }
        }

        return result;
    }

    // Absorbs the whole grow-if-needed -> allocate -> link pipeline: "should this
    // insert grow first" isn't a comparer-dependent decision, so it belongs here in
    // full. Recomputes the bucket index itself, after any grow, rather than accepting
    // one from the caller - the only way to guarantee it's never stale.
    public void Insert(int hashCode, TKey key, TValue value)
    {
        _version++;

        if (Count + 1 > _buckets.Length * MaxLoadFactor)
        {
            Grow();
        }

        var bucketIndex = BucketIndexFor(hashCode);
        var entryIndex = AllocateEntrySlot();

        _entries[entryIndex] = new HashMapEntry<TKey, TValue>(hashCode, _buckets[bucketIndex], key, value);
        _buckets[bucketIndex] = entryIndex;
    }

    private void Grow()
    {
        var oldBuckets = _buckets;
        var oldEntries = _entries;

        var newBuckets = CreateEmptyBuckets(_buckets.Length * ArrayGrowth.GrowthFactor);
        var newEntries = new HashMapEntry<TKey, TValue>[newBuckets.Length];
        var newEntryCount = 0;

        foreach (var bucketHead in oldBuckets)
        {
            for (var i = bucketHead; i >= 0; i = oldEntries[i].Next)
            {
                RehashEntryInto(newBuckets, newEntries, ref newEntryCount, oldEntries[i]);
            }
        }

        _buckets = newBuckets;
        _entries = newEntries;
        _entryCount = newEntryCount;
        _freeListHead = -1;
        _freeCount = 0;
    }

    private static int[] CreateEmptyBuckets(int capacity)
    {
        var buckets = new int[capacity];
        Array.Fill(buckets, -1);
        return buckets;
    }

    private static void RehashEntryInto(
        int[] newBuckets, HashMapEntry<TKey, TValue>[] newEntries, ref int newEntryCount, HashMapEntry<TKey, TValue> entry)
    {
        var bucketIndex = entry.HashCode % newBuckets.Length;

        newEntries[newEntryCount] = entry with { Next = newBuckets[bucketIndex] };
        newBuckets[bucketIndex] = newEntryCount;
        newEntryCount++;
    }

    private int AllocateEntrySlot()
    {
        if (_freeCount > 0)
        {
            var reused = _freeListHead;
            _freeListHead = _entries[reused].Next;
            _freeCount--;
            return reused;
        }

        var appended = _entryCount;
        _entryCount++;
        return appended;
    }

    public void Unlink(int bucketIndex, int previous, int index)
    {
        _version++;

        if (previous < 0)
        {
            _buckets[bucketIndex] = _entries[index].Next;
        }
        else
        {
            _entries[previous] = _entries[previous] with { Next = _entries[index].Next };
        }

        // presumption: allow -- a freed slot is only reachable through the free list,
        // which never yields it as a live entry; this only drops stale references for
        // the GC, not a correctness need.
        _entries[index] = _entries[index] with { Key = default!, Value = default!, Next = _freeListHead };
        _freeListHead = index;
        _freeCount++;
    }

    // One step of a live walk, shared by the enumerator and HashMap.TryAdvance: bucket by bucket, each
    // bucket's chain in turn, the order SnapshotEntries and Grow read. False at the end; throws once the
    // keys have changed since the walk began.
    public bool TryAdvance(ref HashMapPosition position, out int entry)
    {
        if (position.Version != _version)
        {
            throw new InvalidOperationException(KeysChangedMessage);
        }

        entry = position.EntryPlusOne - 1;

        if (entry >= 0)
        {
            entry = _entries[entry].Next;
        }

        while (entry < 0)
        {
            if (position.NextBucket == _buckets.Length)
            {
                position.EntryPlusOne = 0;
                return false;
            }

            entry = _buckets[position.NextBucket++];
        }

        position.EntryPlusOne = entry + 1;
        return true;
    }

    // Empties the map in place, keeping both arrays so a reused map does not reallocate. The version moves on,
    // so a live walk begun before the clear stops rather than reading the slots it emptied.
    public void Clear()
    {
        _version++;
        Array.Fill(_buckets, -1);
        Array.Clear(_entries, 0, _entryCount);
        _entryCount = 0;
        _freeListHead = -1;
        _freeCount = 0;
    }
}
