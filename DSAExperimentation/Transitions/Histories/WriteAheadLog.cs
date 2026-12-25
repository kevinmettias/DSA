namespace DSAExperimentation.Transitions.Histories;

/// <summary>An append-only in-memory write-ahead/event log rebuilt by folding records.</summary>
/// <typeparam name="TState">The state type.</typeparam>
/// <param name="initial">The initial state.</param>
/// <param name="apply">The fold transition applied to each record.</param>
public sealed class WriteAheadLog<TState>(TState initial, Func<TState, string, TState> apply)
{
    private readonly List<string> _records = [];

    /// <summary>The number of logged records.</summary>
    public int Count => _records.Count;

    /// <summary>Appends one record.</summary>
    /// <param name="record">The record text.</param>
    public void Append(string record)
    {
        ArgumentNullException.ThrowIfNull(record);
        _records.Add(record);
    }

    /// <summary>Rebuilds state from a prefix or the whole log, simulating crash recovery.</summary>
    /// <param name="prefixLength">How many records to fold; -1 means all.</param>
    /// <returns>The folded state.</returns>
    public TState Rebuild(int prefixLength = -1)
    {
        var limit = prefixLength < 0 ? _records.Count : Math.Min(prefixLength, _records.Count);
        var state = initial;

        for (var index = 0; index < limit; index++)
        {
            state = apply(state, _records[index]);
        }

        return state;
    }

    /// <summary>Drops the first records after they are durable in a snapshot.</summary>
    /// <param name="count">The number of leading records to truncate.</param>
    public void Truncate(int count)
    {
        if (count < 0 || count > _records.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }

        _records.RemoveRange(0, count);
    }
}
