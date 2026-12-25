namespace DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

// The decrease-key queue as a substitution boundary (program S, S2; ARCHITECTURE 21.9 as revised): a
// priority queue over keys, each held at most once, whose priority can be read and changed in place -
// what Prim's and Dijkstra's textbook forms ask of their frontier. IPriorityQueue releases every element
// pushed, duplicates included, and has no notion of a key, so this is a separate relation, not its
// refinement.
//
// The queues over any key keep their (key, priority) entries in KeyedEntries, a buffer that knows where each
// key is: ComposedIndexedHeap in heap order and ScanIndexedQueue in none. IndexedHeap is the first of them
// specialized to dense int keys, its per-key state in arrays (identity eliminated to an index). A shared
// contract suite holds both to the laws below, and an algorithm written against the contract
// (SemiringPathSearch's keyed form) runs over either.
//
// Laws: Push refuses a key already held and Update one not held; Contains is true exactly for the keys
// pushed and not yet popped; PriorityOf reads a held key's latest priority; TryPop releases a held key of
// highest priority under TOrder (among equal priorities, any one) and stops holding it; Clear stops holding
// every key.
/// <summary>A priority queue over keys, each held once, whose priorities can be read and updated in place.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TPriority">The priority each key is ranked by.</typeparam>
/// <typeparam name="TOrder">The static priority ordering.</typeparam>
public interface IIndexedPriorityQueue<TKey, TPriority, TOrder>
    where TKey : notnull
    where TOrder : struct, IHeapOrder<TPriority>
{
    /// <summary>Gets the number of keys held.</summary>
    int Count { get; }

    /// <summary>Tells whether a key is held.</summary>
    /// <param name="key">The key.</param>
    /// <returns>True when the queue holds it.</returns>
    bool Contains(TKey key);

    /// <summary>Reads a held key's priority.</summary>
    /// <param name="key">A held key.</param>
    /// <returns>Its latest priority.</returns>
    /// <exception cref="ArgumentException">The key is not held.</exception>
    TPriority PriorityOf(TKey key);

    /// <summary>Adds a key with a priority.</summary>
    /// <param name="key">A key not held.</param>
    /// <param name="priority">Its priority.</param>
    /// <exception cref="ArgumentException">The key is already held.</exception>
    void Push(TKey key, TPriority priority);

    /// <summary>Changes a held key's priority.</summary>
    /// <param name="key">A held key.</param>
    /// <param name="priority">Its new priority.</param>
    /// <exception cref="ArgumentException">The key is not held.</exception>
    void Update(TKey key, TPriority priority);

    /// <summary>Reads a key of highest priority without removing it.</summary>
    /// <param name="key">The key, or the default when the queue is empty.</param>
    /// <param name="priority">Its priority, or the default when the queue is empty.</param>
    /// <returns>True when the queue holds a key.</returns>
    bool TryPeek(out TKey key, out TPriority priority);

    /// <summary>Removes and returns a key of highest priority.</summary>
    /// <param name="key">The key, or the default when the queue is empty.</param>
    /// <param name="priority">Its priority, or the default when the queue is empty.</param>
    /// <returns>True when a key was removed.</returns>
    bool TryPop(out TKey key, out TPriority priority);

    /// <summary>Stops holding every key.</summary>
    void Clear();
}
