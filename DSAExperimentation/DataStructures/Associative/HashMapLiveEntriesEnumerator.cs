namespace DSAExperimentation.DataStructures.Associative;

// Walks HashMapLiveEntries: bucket by bucket, each bucket's chain in turn - the order SnapshotEntries
// and Grow read, since a freed slot is reachable only through the free list, never a chain. It keeps
// the version the storage had when the walk began and refuses a step once the keys have changed.
/// <summary>Walks a hash map's entries live; adding or removing a key ends the walk.</summary>
/// <typeparam name="TKey">The map's key type.</typeparam>
/// <typeparam name="TValue">The map's value type.</typeparam>
public ref struct HashMapLiveEntriesEnumerator<TKey, TValue>
{
    private const string KeysChangedMessage =
        "The map's keys changed during the walk; a live view's walk lasts only until a key is added or removed.";

    private readonly HashMapStorage<TKey, TValue>? _storage;
    private readonly int _version;
    private int _nextBucket;
    private int _entry = -1;

    internal HashMapLiveEntriesEnumerator(HashMapStorage<TKey, TValue>? storage)
    {
        _storage = storage;
        _version = storage?.Version ?? 0;
    }

    /// <summary>Gets the entry the walk stands on, its value as the map holds it now.</summary>
    public readonly (TKey Key, TValue Value) Current
    {
        get
        {
            // presumption: allow -- Current is read only after MoveNext returned true, which needs storage.
            var entry = _storage!.Entry(_entry);
            return (entry.Key, entry.Value);
        }
    }

    /// <summary>Moves to the next entry.</summary>
    /// <returns>True while an entry remains.</returns>
    /// <exception cref="InvalidOperationException">A key was added or removed since the walk began.</exception>
    public bool MoveNext()
    {
        if (_storage is null)
        {
            return false;
        }

        if (_storage.Version != _version)
        {
            throw new InvalidOperationException(KeysChangedMessage);
        }

        if (_entry >= 0)
        {
            _entry = _storage.Entry(_entry).Next;
        }

        while (_entry < 0)
        {
            if (_nextBucket == _storage.BucketCount)
            {
                return false;
            }

            _entry = _storage.BucketHead(_nextBucket++);
        }

        return true;
    }
}
