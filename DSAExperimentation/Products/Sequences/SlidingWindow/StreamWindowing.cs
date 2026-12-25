namespace DSAExperimentation.Products.Sequences.SlidingWindow;

/// <summary>A stream event with an event-time timestamp and value.</summary>
/// <param name="Timestamp">The event timestamp.</param>
/// <param name="Value">The event value.</param>
public readonly record struct StreamEvent(long Timestamp, int Value);

/// <summary>Event-time watermark tracking with bounded out-of-order lateness.</summary>
public sealed class EventTimeWatermark
{
    private readonly long _allowedLateness;
    private bool _hasObserved;
    private long _maximumTimestamp;

    /// <summary>Builds a watermark tracker allowing the given lateness.</summary>
    /// <param name="allowedLateness">The nonnegative allowed lateness.</param>
    public EventTimeWatermark(long allowedLateness)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(allowedLateness);
        _allowedLateness = allowedLateness;
    }

    /// <summary>The current watermark, or null before any event is observed.</summary>
    public long? Current => _hasObserved ? _maximumTimestamp - _allowedLateness : null;

    /// <summary>Observes an event timestamp and advances the watermark when appropriate.</summary>
    /// <param name="timestamp">The event timestamp.</param>
    /// <returns>True when the event is late relative to the watermark before updating.</returns>
    public bool Observe(long timestamp)
    {
        var late = _hasObserved && timestamp < _maximumTimestamp - _allowedLateness;
        if (!_hasObserved || timestamp > _maximumTimestamp)
        {
            _maximumTimestamp = timestamp;
            _hasObserved = true;
        }

        return late;
    }

    /// <summary>Tests whether an event timestamp is strictly behind the current watermark.</summary>
    /// <param name="timestamp">The event timestamp.</param>
    /// <returns>True when the timestamp is late.</returns>
    public bool IsLate(long timestamp) => _hasObserved && timestamp < _maximumTimestamp - _allowedLateness;
}

// Windows start at every multiple of the slide, below zero as well as above it, and the window that starts
// at s holds the times s <= t < s + span. An event is therefore in the windows starting at the last multiple
// not after it and at each earlier one still less than a span away: about span / slide of them, however far
// from zero its timestamp is. A tumbling window is the case where the slide is the span.
/// <summary>Tumbling, sliding and session event-time windowing.</summary>
public static class StreamWindowing
{
    /// <summary>Partitions events into fixed-size tumbling windows by timestamp.</summary>
    /// <param name="events">The events.</param>
    /// <param name="size">The window size.</param>
    /// <returns>Windows keyed by their start timestamp, a multiple of the size.</returns>
    public static IReadOnlyDictionary<long, IReadOnlyList<StreamEvent>> Tumbling(
        IReadOnlyList<StreamEvent> events,
        long size)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        return Sliding(events, size, size);
    }

    /// <summary>Builds sliding windows over a fixed span and slide.</summary>
    /// <param name="events">The events.</param>
    /// <param name="span">The window span.</param>
    /// <param name="slide">The slide step; a step longer than the span leaves times in no window.</param>
    /// <returns>Every window that holds an event, keyed by its start timestamp, a multiple of the slide.</returns>
    /// <exception cref="OverflowException">An event is within a span of the smallest timestamp.</exception>
    public static IReadOnlyDictionary<long, IReadOnlyList<StreamEvent>> Sliding(
        IReadOnlyList<StreamEvent> events,
        long span,
        long slide)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(span);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slide);
        var result = new Dictionary<long, List<StreamEvent>>();

        foreach (var streamEvent in events)
        {
            var remainder = streamEvent.Timestamp % slide;
            var sinceLastStart = remainder < 0 ? remainder + slide : remainder;

            for (var elapsed = sinceLastStart; elapsed < span; elapsed += slide)
            {
                var start = checked(streamEvent.Timestamp - elapsed);

                if (!result.TryGetValue(start, out var window))
                {
                    window = [];
                    result[start] = window;
                }

                window.Add(streamEvent);

                if (slide >= span - elapsed)
                {
                    break;
                }
            }
        }

        return result.ToDictionary(pair => pair.Key, pair => (IReadOnlyList<StreamEvent>)pair.Value);
    }

    /// <summary>Splits sorted events into session windows on inactivity gaps.</summary>
    /// <param name="events">The events, in timestamp order.</param>
    /// <param name="gap">The maximum inactivity gap within one session.</param>
    /// <returns>The session event groups.</returns>
    public static IReadOnlyList<IReadOnlyList<StreamEvent>> Sessions(
        IReadOnlyList<StreamEvent> events,
        long gap)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(gap);

        if (events.Count == 0)
        {
            return [];
        }

        var sessions = new List<IReadOnlyList<StreamEvent>>();
        var current = new List<StreamEvent> { events[0] };

        for (var index = 1; index < events.Count; index++)
        {
            if (events[index].Timestamp - events[index - 1].Timestamp > gap)
            {
                sessions.Add(current);
                current = [];
            }

            current.Add(events[index]);
        }

        sessions.Add(current);
        return sessions;
    }
}
