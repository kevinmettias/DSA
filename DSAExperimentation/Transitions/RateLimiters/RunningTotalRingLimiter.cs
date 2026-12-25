using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Transitions.RateLimiters;

// The ring with its sum kept (program S; the dedicated arm run 25 asked for): SlidingWindowLimiter's one slot per moment
// in the window, with the window's admissions held as a running total instead of summed on every call. Moving time on
// clears the slots of the moments that left the window - the slots the new moments will reuse - and takes their
// admissions off the total, so a call costs the moments it skipped, at most a window, and amortized O(1) over a stream
// whose time moves a step at a time.
/// <summary>Admits at most a limit of requests in any window of a fixed length, from a ring of slots and a running total.</summary>
public sealed class RunningTotalRingLimiter : ISlidingWindowLimiter
{
    private readonly int _limit;
    private readonly int _windowLength;
    private readonly int[] _admissionsBySlot;
    private long _latest = long.MinValue;
    private int _total;

    /// <summary>Creates the limiter with no admissions in its window.</summary>
    /// <param name="limit">The most requests any window admits, at least 1.</param>
    /// <param name="windowLength">The window's length in time units, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> or <paramref name="windowLength"/> is below 1.</exception>
    public RunningTotalRingLimiter(int limit, int windowLength)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(windowLength, 1);
        (_limit, _windowLength, _admissionsBySlot) = (limit, windowLength, new int[windowLength]);
    }

    /// <inheritdoc/>
    public bool TryAdmit(int now)
    {
        if (now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, RateLimiterMessages.TimeRunsBackwards);
        }

        ExpireUpTo(now);

        if (_total >= _limit)
        {
            return false;
        }

        _admissionsBySlot[SlotOf(now)]++;
        _total++;
        return true;
    }

    // Clears the slots of the moments after the latest one named, up to now and at most a window of them: each is the
    // slot of a moment a whole window older, which has left the window.
    private void ExpireUpTo(int now)
    {
        var lastKept = Math.Max(_latest, (long)now - _windowLength);

        for (var moment = lastKept + 1; moment <= now; moment++)
        {
            var slot = SlotOf(moment);
            _total -= _admissionsBySlot[slot];
            _admissionsBySlot[slot] = 0;
        }

        _latest = now;
    }

    private int SlotOf(long moment) => (int)LeastResidue.Of(moment, _windowLength);
}
