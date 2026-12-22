using DSAExperimentation.Algorithms.Graphs.Compilers;

namespace DSAExperimentation.Mechanisms.Transactions;

/// <summary>A multiversion key-value store with snapshot-isolated transactions.</summary>
public sealed class MvccStore
{
    private readonly Dictionary<string, List<Version>> _versions = new(StringComparer.Ordinal);
    private readonly Dictionary<long, Transaction> _transactions = [];
    private long _nextTransaction;
    private long _commitClock;

    /// <summary>Begins a transaction with the current committed snapshot.</summary>
    /// <returns>The transaction id.</returns>
    public long Begin()
    {
        var id = ++_nextTransaction;
        _transactions[id] = new Transaction(_commitClock);
        return id;
    }

    /// <summary>Reads a key at a transaction's snapshot.</summary>
    /// <param name="transactionId">The transaction id.</param>
    /// <param name="key">The key.</param>
    /// <param name="value">The snapshot value when present.</param>
    /// <returns>True when the snapshot sees a live value.</returns>
    public bool TryGet(long transactionId, string key, out string value)
    {
        ArgumentNullException.ThrowIfNull(key);
        var transaction = _transactions[transactionId];

        if (transaction.Pending.TryGetValue(key, out var pending))
        {
            if (pending is null)
            {
                value = string.Empty;
                return false;
            }

            value = pending;
            return true;
        }

        if (!_versions.TryGetValue(key, out var versions))
        {
            value = string.Empty;
            return false;
        }

        for (var index = versions.Count - 1; index >= 0; index--)
        {
            if (versions[index].CommitTime <= transaction.Snapshot)
            {
                if (versions[index].Value is null)
                {
                    value = string.Empty;
                    return false;
                }

                value = versions[index].Value!;
                return true;
            }
        }

        value = string.Empty;
        return false;
    }

    /// <summary>Stages a write in a transaction.</summary>
    /// <param name="transactionId">The transaction id.</param>
    /// <param name="key">The key.</param>
    /// <param name="value">The value.</param>
    public void Set(long transactionId, string key, string value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        _transactions[transactionId].Pending[key] = value;
    }

    /// <summary>Stages a delete in a transaction.</summary>
    /// <param name="transactionId">The transaction id.</param>
    /// <param name="key">The key.</param>
    public void Delete(long transactionId, string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        _transactions[transactionId].Pending[key] = null;
    }

    /// <summary>Commits a transaction at a new commit timestamp.</summary>
    /// <param name="transactionId">The transaction id.</param>
    public void Commit(long transactionId)
    {
        var transaction = _transactions[transactionId];
        var commitTime = ++_commitClock;

        foreach (var (key, value) in transaction.Pending)
        {
            if (!_versions.TryGetValue(key, out var versions))
            {
                versions = [];
                _versions[key] = versions;
            }

            versions.Add(new Version(commitTime, value));
        }

        _transactions.Remove(transactionId);
    }

    private sealed class Transaction(long snapshot)
    {
        public long Snapshot { get; } = snapshot;

        public Dictionary<string, string?> Pending { get; } = new(StringComparer.Ordinal);
    }

    private sealed record Version(long CommitTime, string? Value);
}

/// <summary>An operation in a conflict schedule.</summary>
/// <param name="Transaction">The transaction label.</param>
/// <param name="Item">The data item.</param>
/// <param name="IsWrite">Whether the operation is a write.</param>
public sealed record ScheduleOperation(string Transaction, string Item, bool IsWrite);

/// <summary>Conflict serializability via the precedence graph cycle test.</summary>
public static class Serializability
{
    /// <summary>Checks whether a schedule is conflict-serializable.</summary>
    /// <param name="operations">The ordered operations.</param>
    /// <returns>True when the precedence graph is acyclic.</returns>
    public static bool IsConflictSerializable(IReadOnlyList<ScheduleOperation> operations)
    {
        ArgumentNullException.ThrowIfNull(operations);
        var names = operations.Select(operation => operation.Transaction).Distinct().Order().ToList();
        var index = names.Select((name, position) => (name, position)).ToDictionary(pair => pair.name, pair => pair.position);
        var edges = new List<(int From, int To)>();

        for (var first = 0; first < operations.Count; first++)
        {
            for (var second = first + 1; second < operations.Count; second++)
            {
                if (operations[first].Transaction != operations[second].Transaction
                    && operations[first].Item == operations[second].Item
                    && (operations[first].IsWrite || operations[second].IsWrite))
                {
                    edges.Add((index[operations[first].Transaction], index[operations[second].Transaction]));
                }
            }
        }

        return !DeadlockDetection.HasDeadlock(names.Count, [.. edges.Distinct()]);
    }
}
