using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// LIRS (Jiang and Zhang, 2002) ranks a key by how many others were used between its last two uses, not by
// how long ago the last one was. The keys with the shortest such gaps, the low ones, take nearly all of
// the cache; the rest take the little that is left and are what is given up, first in first out. A stack
// of keys by last use, with the names of some that left, decides who is low: a key used while still in the
// stack had a shorter gap than the low key at the bottom, and takes its place. The stack always ends in a
// low key, so everything in it is a fair challenger.
//
// The paper lets the stack grow without bound; here only so many names are remembered, the latest to leave.
//
// A struct whose state lives in the ledger it references, so a copy shares one history. The default value
// has none and is not a usable policy.
/// <summary>An eviction policy that gives up the keys whose uses are furthest apart.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct LirsEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    private const int Only = 0;

    // The paper gives a hundredth of the cache to the keys that are not low.
    private const int OthersShare = 100;
    private const int RememberedPerEntry = 2;

    private readonly Ledger _ledger;

    /// <summary>Creates a policy with no key recorded, a hundredth of the cache for keys that are not low.</summary>
    /// <param name="capacity">How many entries the cache holds, at least 1.</param>
    public LirsEvictionPolicy(int capacity)
        : this(capacity - Math.Max(1, capacity / OthersShare), capacity * RememberedPerEntry) => ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);

    /// <summary>Creates a policy with no key recorded.</summary>
    /// <param name="mostLow">How many keys may be low at once, fewer than the cache holds.</param>
    /// <param name="mostRemembered">How many keys to remember after they left.</param>
    public LirsEvictionPolicy(int mostLow, int mostRemembered)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mostLow);
        ArgumentOutOfRangeException.ThrowIfNegative(mostRemembered);
        _ledger = new(mostLow, mostRemembered);
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        if (_ledger.Low.Has(key))
        {
            _ledger.Stack.PlaceFirst(key, Only);
            _ledger.Prune();
        }
        else if (_ledger.Others.TryFind(key, out _))
        {
            Use(key);
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key)
    {
        _ledger.Left.Remove(key);

        // Until there are as many low keys as there may be, whoever comes is one.
        if (_ledger.Low.Count < _ledger.MostLow)
        {
            _ledger.Low.TryAdd(key);
            _ledger.Stack.PlaceFirst(key, Only);
        }
        else
        {
            Use(key);
        }

        while (_ledger.Left.Count > _ledger.MostRemembered)
        {
            _ledger.Stack.Remove(_ledger.Left.TakeLast(Only));
        }
    }

    /// <inheritdoc/>
    public void OnRemove(TKey key)
    {
        _ledger.Low.TryRemove(key);
        _ledger.Others.Remove(key);
        _ledger.Stack.Remove(key);
        _ledger.Prune();
    }

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        if (_ledger.Others.Count == 0)
        {
            _ledger.DemoteBottom();
        }

        if (_ledger.Others.Count == 0)
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var victim = _ledger.Others.TakeLast(Only);

        if (_ledger.Stack.TryFind(victim, out _))
        {
            _ledger.Left.PlaceFirst(victim, Only);
        }

        return victim;
    }

    // A key that is not low is used, or comes in: if the stack still has it, its gap was short.
    private void Use(TKey key)
    {
        var hadShortGap = _ledger.MostLow > 0 && _ledger.Stack.TryFind(key, out _);
        _ledger.Stack.PlaceFirst(key, Only);

        if (!hadShortGap)
        {
            _ledger.Others.PlaceFirst(key, Only);
            _ledger.Prune();
            return;
        }

        _ledger.Others.Remove(key);
        _ledger.Low.TryAdd(key);

        if (_ledger.Low.Count > _ledger.MostLow)
        {
            _ledger.DemoteBottom();
        }
    }

    private sealed class Ledger(int mostLow, int mostRemembered)
    {
        public int MostLow { get; } = mostLow;

        public int MostRemembered { get; } = mostRemembered;

        // Low keys all, others and names some of them, by last use.
        public KeyedSegments<TKey> Stack { get; } = new(1);

        public Set<TKey> Low { get; } = new();

        // The held keys that are not low, by when they last became or were found so.
        public KeyedSegments<TKey> Others { get; } = new(1);

        // The names in the stack of keys no longer held, by when they left.
        public KeyedSegments<TKey> Left { get; } = new(1);

        // The low key used longest ago joins the others.
        public void DemoteBottom()
        {
            if (Low.Count == 0)
            {
                return;
            }

            var bottom = Stack.TakeLast(Only);
            Low.TryRemove(bottom);
            Others.PlaceFirst(bottom, Only);
            Prune();
        }

        // Down to the lowest low key: nothing below it could take its place.
        public void Prune()
        {
            while (Stack.Count > 0 && !Low.Has(Stack.LastOf(Only)))
            {
                Left.Remove(Stack.TakeLast(Only));
            }
        }
    }
}
