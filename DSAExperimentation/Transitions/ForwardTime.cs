namespace DSAExperimentation.Transitions;

// Moments are passed in and never read (§17.6c), so a structure that lets things lapse takes its callers' word for the time.
// All of them ask the same of it: no call may name an earlier moment than one before it. Before the first call the time is
// the least there is, so what a structure holds then needs no flag to say that nothing has happened yet.
/// <summary>The latest moment the callers of a timed structure have named.</summary>
internal struct ForwardTime
{
    internal const string RunsBackwardsMessage = "Time must not run backwards.";

    private int _latest;

    /// <summary>Starts before every moment.</summary>
    public ForwardTime() => _latest = int.MinValue;

    /// <summary>Moves on to a moment.</summary>
    /// <param name="now">The moment a call names.</param>
    /// <returns>The latest moment before it, the least one when there was none.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a moment already named.</exception>
    public int AdvanceTo(int now)
    {
        var before = _latest;

        if (now < before)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, RunsBackwardsMessage);
        }

        _latest = now;
        return before;
    }
}
