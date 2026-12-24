using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// A third shipped policy for PolicyCache (the architecture review of 2026-12-04, its Mechanisms
// family): the victim is drawn uniformly from the entries the cache holds. It is deliberately the
// policy the specialized caches cannot express - LRU needs recency and LFU frequency, while random
// needs neither - so it shows the policy seam admitting rules the fast paths do not carry.
//
// Randomness is injected, never read from a hidden generator (§17.6c): the caller passes the Random
// the policy draws from, so a test replays a seed and a game or simulation keeps its own stream.
//
// A struct whose state lives in the list, map and random stream it references, so a copy shares one
// history and PolicyCache can take it as a type argument. It must be constructed with a random
// stream; the default value has none and is not a usable policy.
//
// The policy keeps its own presence list and index map, because the cache tells it about insertions
// but never about the eviction it asks for; a swap-remove keeps the list dense.
/// <summary>Gives up a uniformly random entry, drawing from a caller-supplied random stream.</summary>
/// <typeparam name="TKey">The key type the cache is keyed by.</typeparam>
public readonly struct RandomEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private readonly Random _random;
    private readonly List<TKey> _keys;
    private readonly HashMap<TKey, int> _indexByKey;

    /// <summary>Creates a policy that draws its victims from a caller's random stream.</summary>
    /// <param name="random">The random stream the victim's index is drawn from.</param>
    public RandomEvictionPolicy(Random random)
    {
        _random = random;
        _keys = [];
        _indexByKey = new HashMap<TKey, int>();
    }

    /// <summary>Records an access, which the random policy ignores: every entry is equally likely.</summary>
    /// <param name="key">The key that was used.</param>
    public void OnAccess(TKey key)
    {
    }

    /// <summary>Records a new key as a candidate for eviction.</summary>
    /// <param name="key">The key that was inserted.</param>
    public void OnInsert(TKey key)
    {
        _indexByKey.Set(key, _keys.Count);
        _keys.Add(key);
    }

    /// <summary>Forgets a key the cache removed, keeping the presence list dense.</summary>
    /// <param name="key">The key that was removed.</param>
    public void OnRemove(TKey key)
    {
        if (_indexByKey.TryGetValue(key, out var index))
        {
            Forget(index);
        }
    }

    /// <summary>Draws a victim uniformly from the keys inserted, forgetting it.</summary>
    /// <param name="newcomer">The key that will take the room, which this rule does not read.</param>
    /// <returns>The key whose entry makes room for a new one.</returns>
    /// <exception cref="InvalidOperationException">The policy holds no key to give up.</exception>
    public TKey SelectVictim(TKey newcomer)
    {
        if (_keys.Count == 0)
        {
            throw new InvalidOperationException("The eviction policy holds no key to give up.");
        }

        var index = _random.Next(_keys.Count);
        var victim = _keys[index];
        Forget(index);
        return victim;
    }

    // Swap-remove: the last key fills the vacated slot, so the list stays dense.
    private void Forget(int index)
    {
        var forgotten = _keys[index];
        var last = _keys.Count - 1;
        _keys[index] = _keys[last];
        _indexByKey.Set(_keys[index], index);
        _keys.RemoveAt(last);
        _indexByKey.TryRemove(forgotten);
    }
}
