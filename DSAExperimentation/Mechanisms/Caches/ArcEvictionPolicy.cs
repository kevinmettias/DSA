using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// ARC, the adaptive replacement cache (Megiddo and Modha, 2003): the keys used once and the keys used more
// often, each by recency, with the names of as many again that left either list. A key asked for while its
// name is remembered says which list was too short, and the share of the cache meant for keys used once
// moves that way, by more the fewer names that side has. Nothing has to be tuned.
//
// The share moves before the victim is chosen, and whose name it was breaks a tie, so the policy must know
// the newcomer: that is why SelectVictim is told.
//
// A struct whose state lives in the ledger it references, so a copy shares one history. The default value
// has none and is not a usable policy.
/// <summary>An eviction policy that shares the cache between recent and frequent keys by which it missed.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct ArcEvictionPolicy<TKey> : IVictimSequence<TKey>
    where TKey : notnull
{
    // The paper's T1, T2, B1 and B2.
    private const int Once = 0;
    private const int Often = 1;
    private const int OnceLeft = 2;
    private const int OftenLeft = 3;
    private const int Segments = 4;

    private readonly Ledger _ledger;

    private KeyedSegments<TKey> Keys => _ledger.Keys;

    /// <summary>Creates a policy with no key recorded.</summary>
    /// <param name="capacity">How many entries the cache holds, at least 1.</param>
    public ArcEvictionPolicy(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        _ledger = new(capacity);
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        if (Keys.TryFind(key, out var segment) && IsHeldIn(segment))
        {
            Keys.PlaceFirst(key, Often);
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key)
    {
        Learn(key);
        _ledger.HasLearned = false;
        Keys.PlaceFirst(key, Keys.TryFind(key, out _) ? Often : Once);
        ForgetNames();
    }

    /// <inheritdoc/>
    public void OnRemove(TKey key) => Keys.Remove(key);

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        Learn(newcomer);
        var once = Keys.CountOf(Once);
        var often = Keys.CountOf(Often);

        if (once + often == 0)
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var leftOften = Keys.TryFind(newcomer, out var segment) && segment == OftenLeft;
        var isShareFull = once > _ledger.OnceShare || (leftOften && once == _ledger.OnceShare);
        var from = often == 0 || (once > 0 && isShareFull) ? Once : Often;
        var victim = Keys.LastOf(from);
        Keys.PlaceFirst(victim, from == Once ? OnceLeft : OftenLeft);

        return victim;
    }

    private static bool IsHeldIn(int segment) => segment is Once or Often;

    // Once for a newcomer, however many victims it takes, and also when it takes none.
    private void Learn(TKey newcomer)
    {
        if (_ledger.HasLearned || !Keys.TryFind(newcomer, out var segment) || IsHeldIn(segment))
        {
            return;
        }

        var (onceLeft, oftenLeft) = ((double)Keys.CountOf(OnceLeft), (double)Keys.CountOf(OftenLeft));
        _ledger.HasLearned = true;
        _ledger.OnceShare = segment == OnceLeft
            ? Math.Min(_ledger.Capacity, _ledger.OnceShare + Math.Max(1, oftenLeft / onceLeft))
            : Math.Max(0, _ledger.OnceShare - Math.Max(1, onceLeft / oftenLeft));
    }

    // Names and keys used once are at most as many as the cache holds, and all together twice as many.
    private void ForgetNames()
    {
        while (Keys.CountOf(OnceLeft) > 0 && Keys.CountOf(Once) + Keys.CountOf(OnceLeft) > _ledger.Capacity)
        {
            Keys.TakeLast(OnceLeft);
        }

        while (Keys.CountOf(OftenLeft) > 0 && Keys.Count - _ledger.Capacity > _ledger.Capacity)
        {
            Keys.TakeLast(OftenLeft);
        }
    }

    private sealed class Ledger(int capacity)
    {
        public int Capacity { get; } = capacity;

        public KeyedSegments<TKey> Keys { get; } = new(Segments);

        // The paper's p: how many entries the keys used once should have.
        public double OnceShare { get; set; }

        public bool HasLearned { get; set; }
    }
}
