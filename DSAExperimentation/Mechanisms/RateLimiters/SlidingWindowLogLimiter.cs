using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Mechanisms.RateLimiters;

// The sliding-window log: the same rule SlidingWindowLimiter enforces - at most a fixed number of
// admissions in any window of a fixed length, counted at a moment the caller names - kept as the
// moments of the admissions still inside the window, oldest first. Expired moments leave from the
// front, a new admission joins the back, and the limit is the log's capacity: a full log after expiry
// IS a full window, so the bounded queue refusing an insertion is the limiter refusing an event.
//
// The tradeoff against the ring of per-moment slots: each decision costs amortized O(1) (every moment
// is expired at most once) and the memory is O(limit) whatever the window's length, where the ring
// pays O(window) per decision and O(window) memory whatever the limit. A long window with a small
// limit wants the log; a short window with a large limit wants the ring.
//
// The log is IBoundedQueue, the weakest contract that states "first in, first out, and refuse past a
// capacity", so any witness of it can hold the moments. Time is passed in and must not run backwards.
/// <summary>
/// A sliding-window rate limiter that records the moment of each admission still inside the window in a
/// bounded queue whose capacity is the limit.
/// </summary>
/// <typeparam name="TLog">The bounded queue holding admission moments, oldest first.</typeparam>
public sealed class SlidingWindowLogLimiter<TLog> : ISlidingWindowLimiter
    where TLog : class, IBoundedQueue<int>
{
    private const string WindowMessage = "A window must be at least one unit long.";
    private const string LogMessage = "The admission log must start empty.";

    private readonly TLog _log;
    private readonly int _windowLength;
    private int _latest = int.MinValue;

    /// <summary>Creates a limiter that admits at most the log's capacity of events in any window.</summary>
    /// <param name="log">An empty bounded queue; its capacity, at least 1, is the most admissions a window holds.</param>
    /// <param name="windowLength">How many consecutive moments a window spans, at least 1.</param>
    /// <exception cref="ArgumentException"><paramref name="log"/> already holds moments.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="windowLength"/> is below 1.</exception>
    public SlidingWindowLogLimiter(TLog log, int windowLength)
    {
        if (log.Count != 0)
        {
            throw new ArgumentException(LogMessage, nameof(log));
        }

        _log = log;
        _windowLength = windowLength >= 1
            ? windowLength
            : throw new ArgumentOutOfRangeException(nameof(windowLength), windowLength, WindowMessage);
    }

    /// <summary>Admits an event at a moment when the window ending there has room, recording it.</summary>
    /// <param name="now">The moment of the event, never earlier than a moment already passed.</param>
    /// <returns>true when the event was admitted; false, recording nothing, when the window is full.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a moment already passed.</exception>
    public bool TryAdmit(int now)
    {
        if (now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, RateLimiterMessages.TimeRunsBackwards);
        }

        _latest = now;

        // An admission at moment m is inside the window ending at now while m > now - windowLength,
        // computed in long so the law holds at the int extremes too.
        while (_log.TryPeek(out var oldest) && oldest <= now - (long)_windowLength)
        {
            _ = _log.TryDequeue(out _);
        }

        return _log.TryEnqueue(now);
    }
}
