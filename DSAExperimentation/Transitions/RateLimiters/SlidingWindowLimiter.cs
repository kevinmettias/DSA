using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Transitions.RateLimiters;

// The review's expiration family (the architecture review of 2026-12-04, its Mechanisms family) names
// "sliding-window counters, leases and rate limiters". This is the sliding-window form: at most a
// fixed number of admissions in any window of a fixed length, counted at a moment the caller names.
//
// A ring of one slot per moment in the window holds each moment's admissions; a slot is reused only
// once its moment is a whole window old, so resetting it never discards an admission still inside the
// window. Deciding sums the window's live slots, O(window) per call and no allocation - the bucketed
// deadline queue's tradeoff, stated rather than hidden. Time is passed in and must not run backwards.
/// <summary>Admits at most a fixed number of events in any window of a fixed length.</summary>
/// <param name="limit">How many events a window admits, at least 1.</param>
/// <param name="windowLength">How long the window is, in the caller's time units, at least 1.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="limit"/> or <paramref name="windowLength"/> is below 1.</exception>
public sealed class SlidingWindowLimiter(int limit, int windowLength) : ISlidingWindowLimiter
{
    private const string LimitMessage = "A limiter must admit at least one event per window.";
    private const string WindowMessage = "A window must be at least one unit long.";

    private readonly int _limit = limit >= 1 ? limit : throw new ArgumentOutOfRangeException(nameof(limit), limit, LimitMessage);
    private readonly int _windowLength = windowLength >= 1 ? windowLength : throw new ArgumentOutOfRangeException(nameof(windowLength), windowLength, WindowMessage);
    private readonly int[] _admissionsBySlot = new int[windowLength];
    private readonly int[] _momentBySlot = new int[windowLength];
    private int _latest = int.MinValue;

    /// <summary>Admits an event at a named moment when the window still has room.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the event was admitted; false when the window already holds its limit.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryAdmit(int now)
    {
        if (now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, RateLimiterMessages.TimeRunsBackwards);
        }

        _latest = now;
        var slot = SlotOf(now);

        if (_momentBySlot[slot] != now)
        {
            _momentBySlot[slot] = now;
            _admissionsBySlot[slot] = 0;
        }

        if (Count(now) >= _limit)
        {
            return false;
        }

        _admissionsBySlot[slot]++;
        return true;
    }

    /// <summary>Counts the events admitted inside the window ending at a named moment.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>How many events the window holds.</returns>
    public int Count(int now)
    {
        var total = 0;

        for (var slot = 0; slot < _windowLength; slot++)
        {
            // The threshold is computed in long so the law holds at the int extremes too.
            if (_momentBySlot[slot] > now - (long)_windowLength)
            {
                total += _admissionsBySlot[slot];
            }
        }

        return total;
    }

    private int SlotOf(int moment) => LeastResidue.Of(moment, _windowLength);
}
