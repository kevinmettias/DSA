using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Caches;

// Segmented LRU (Karedla, Love and Wherry, 1994): a new key is on probation and one used again is
// protected, each segment in order of use. The protected segment is bounded, and what falls out of it goes
// back on probation rather than out of the cache. A scan of keys asked for once then passes through the
// probationary segment and leaves the protected one alone.
//
// A struct whose state lives in the segments it references, as the other policies are, so a copy shares one
// history. The default value has none and is not a usable policy.
/// <summary>An eviction policy that gives up keys used once before keys used again, each kind by recency.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
public readonly struct SegmentedLruEvictionPolicy<TKey> : IVictimPreview<TKey>
    where TKey : notnull
{
    private const int Probation = 0;
    private const int Protected = 1;
    private const int Segments = 2;

    private readonly KeyedSegments<TKey> _keys = new(Segments);
    private readonly int _mostProtected;

    /// <inheritdoc/>
    public bool IsEmpty => _keys.Count == 0;

    /// <inheritdoc/>
    public TKey NextVictim => IsEmpty ? throw new InvalidOperationException(CacheConstants.NoVictimMessage) : _keys.LastOf(VictimSegment);

    private int VictimSegment => _keys.CountOf(Probation) > 0 ? Probation : Protected;

    /// <summary>Creates a policy with no key recorded.</summary>
    /// <param name="mostProtected">How many keys may be protected at once, 0 or more; four fifths of the entries is common.</param>
    public SegmentedLruEvictionPolicy(int mostProtected)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mostProtected);
        _mostProtected = mostProtected;
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        if (!_keys.TryFind(key, out _))
        {
            return;
        }

        _keys.PlaceFirst(key, Protected);

        if (_keys.CountOf(Protected) > _mostProtected)
        {
            _keys.PlaceFirst(_keys.LastOf(Protected), Probation);
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key) => _keys.PlaceFirst(key, Probation);

    /// <inheritdoc/>
    public void OnRemove(TKey key) => _keys.Remove(key);

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        var victim = NextVictim;
        _keys.Remove(victim);

        return victim;
    }
}
