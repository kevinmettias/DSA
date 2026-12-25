namespace DSAExperimentation.Transitions.Histories;

/// <summary>A state checkpoint paired with the number of log inputs already folded.</summary>
/// <param name="State">The checkpoint state.</param>
/// <param name="InputCount">How many log entries produced it.</param>
public sealed record ReplayCheckpoint<TState>(TState State, int InputCount);

/// <summary>Deterministic state rebuilds and checkpoint rollback from an input log.</summary>
public static class DeterministicReplay
{
    /// <summary>Folds a log prefix into a state.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <param name="initial">The initial state.</param>
    /// <param name="log">The input log.</param>
    /// <param name="step">The deterministic transition.</param>
    /// <param name="count">How many log entries to fold.</param>
    /// <returns>The resulting state.</returns>
    public static TState Rebuild<TState>(
        TState initial,
        IReadOnlyList<int> log,
        Func<TState, int, TState> step,
        int count = -1)
    {
        ArgumentNullException.ThrowIfNull(log);
        ArgumentNullException.ThrowIfNull(step);
        var limit = count < 0 ? log.Count : Math.Min(count, log.Count);
        var state = initial;

        for (var index = 0; index < limit; index++)
        {
            state = step(state, log[index]);
        }

        return state;
    }

    /// <summary>Captures a checkpoint after folding a prefix of the log.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <param name="initial">The initial state.</param>
    /// <param name="log">The input log.</param>
    /// <param name="step">The deterministic transition.</param>
    /// <param name="count">The prefix length.</param>
    /// <returns>The checkpoint.</returns>
    public static ReplayCheckpoint<TState> Capture<TState>(
        TState initial,
        IReadOnlyList<int> log,
        Func<TState, int, TState> step,
        int count)
    {
        ArgumentNullException.ThrowIfNull(log);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        return new ReplayCheckpoint<TState>(Rebuild(initial, log, step, count), count);
    }

    /// <summary>Restores the checkpoint and replays a replacement suffix from it.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <param name="checkpoint">The rollback checkpoint.</param>
    /// <param name="replacementSuffix">The new log suffix after the checkpoint.</param>
    /// <param name="step">The deterministic transition.</param>
    /// <returns>The rebuilt state.</returns>
    public static TState RollbackAndReplay<TState>(
        ReplayCheckpoint<TState> checkpoint,
        IReadOnlyList<int> replacementSuffix,
        Func<TState, int, TState> step)
    {
        ArgumentNullException.ThrowIfNull(checkpoint);
        ArgumentNullException.ThrowIfNull(replacementSuffix);
        return Rebuild(checkpoint.State, replacementSuffix, step);
    }

    /// <summary>Says whether replaying the log from initial reaches expected.</summary>
    /// <typeparam name="TState">The state type.</typeparam>
    /// <param name="initial">The initial state.</param>
    /// <param name="log">The input log.</param>
    /// <param name="step">The deterministic transition.</param>
    /// <param name="expected">The observed state.</param>
    /// <returns>True when replay matches exactly.</returns>
    public static bool ReplaysTo<TState>(
        TState initial,
        IReadOnlyList<int> log,
        Func<TState, int, TState> step,
        TState expected) =>
        EqualityComparer<TState>.Default.Equals(Rebuild(initial, log, step), expected);
}
