using DSAExperimentation.Relations.Maps;
using DSAExperimentation.Relations.Maps.Probabilistic;

namespace DSAExperimentation.Transitions.Retention.Caches;

// W-TinyLFU (Einziger, Friedman and Manes, 2017). How often each key was asked for, held or not, is kept
// in a count-min sketch, halved every so many uses so that old fame fades. When room is needed, the key
// about to leave the main part and the one about to enter it are compared, and the one asked for less
// goes. New keys first pass through a small window kept by recency, or a sudden favorite could not live
// long enough to be counted. The main part may follow any rule that can show its next victim.
//
// With a window of one entry this is TinyLFU itself, one request late: a cache that promises to hold what
// it was just given can refuse it only when the next key comes.
//
// A struct whose state lives in the ledger it references, so a copy shares one history. The default value
// has none and is not a usable policy.
/// <summary>An eviction policy that lets a key past a small window only if it is asked for more than what it replaces.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TMain">The rule of the main part; segmented LRU in the paper.</typeparam>
public readonly struct WindowTinyLfuEvictionPolicy<TKey, TMain> : IVictimSequence<TKey>
    where TKey : notnull
    where TMain : struct, IVictimPreview<TKey>
{
    private const int Only = 0;
    private const int WindowShare = 100;

    // Enough buckets that few of the keys that matter share one in every row.
    private const int BucketsPerEntry = 8;
    private const int Rows = 4;
    private const int UsesPerEntry = 10;

    private readonly Ledger _ledger;

    /// <summary>Creates a policy with no key recorded.</summary>
    /// <param name="capacity">How many entries the cache holds, at least 1.</param>
    /// <param name="main">The main part's rule, which must know no key yet and serve this policy alone.</param>
    /// <param name="window">How many entries the window has; a hundredth of the cache when left out.</param>
    public WindowTinyLfuEvictionPolicy(int capacity, TMain main, int? window = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        var windowSize = window ?? Math.Max(1, capacity / WindowShare);
        ArgumentOutOfRangeException.ThrowIfLessThan(windowSize, 1, nameof(window));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(windowSize, capacity, nameof(window));
        _ledger = new(main, windowSize, new(capacity * BucketsPerEntry, Rows), (long)capacity * UsesPerEntry);
    }

    /// <inheritdoc/>
    public void OnAccess(TKey key)
    {
        _ledger.CountUse(key);

        if (_ledger.Window.TryFind(key, out _))
        {
            _ledger.Window.PlaceFirst(key, Only);
        }
        else
        {
            _ledger.Main.OnAccess(key);
        }
    }

    /// <inheritdoc/>
    public void OnInsert(TKey key)
    {
        _ledger.CountUse(key);
        _ledger.Window.PlaceFirst(key, Only);

        // While the cache is filling nothing has to leave, and the window's last key moves on uncontested.
        if (_ledger.Window.Count > _ledger.WindowSize)
        {
            _ledger.Main.OnInsert(_ledger.Window.TakeLast(Only));
        }
    }

    /// <inheritdoc/>
    public void OnRemove(TKey key)
    {
        if (!_ledger.Window.Remove(key))
        {
            _ledger.Main.OnRemove(key);
        }
    }

    /// <inheritdoc/>
    public TKey SelectVictim(TKey newcomer)
    {
        if (_ledger.Window.Count < _ledger.WindowSize && !_ledger.Main.IsEmpty)
        {
            return _ledger.Main.SelectVictim(newcomer);
        }

        if (_ledger.Window.Count == 0)
        {
            throw new InvalidOperationException(CacheConstants.NoVictimMessage);
        }

        var candidate = _ledger.Window.TakeLast(Only);

        if (_ledger.Main.IsEmpty || _ledger.UsesOf(candidate) <= _ledger.UsesOf(_ledger.Main.NextVictim))
        {
            return candidate;
        }

        var victim = _ledger.Main.SelectVictim(candidate);
        _ledger.Main.OnInsert(candidate);

        return victim;
    }

    private sealed class Ledger(TMain main, int windowSize, FrequencySketch<TKey, LeastOfRows> uses, long usesPerHalving)
    {
        private long _counted;

        // A field, not a property: a call through a property would act on a copy of the struct.
        public TMain Main = main;

        public int WindowSize { get; } = windowSize;

        public KeyedSegments<TKey> Window { get; } = new(1);

        public long UsesOf(TKey key) => uses.Estimate(key);

        public void CountUse(TKey key)
        {
            uses.Add(key);
            _counted++;

            if (_counted == usesPerHalving)
            {
                uses.Halve();
                _counted /= 2;
            }
        }
    }
}
