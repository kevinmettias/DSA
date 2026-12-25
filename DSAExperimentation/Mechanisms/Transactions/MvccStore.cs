using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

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

    /// <summary>
    /// Commits a transaction at a new commit timestamp unless it lost a write-write conflict: the first of two
    /// concurrent writers of a key to commit wins, and the other is aborted so that no update is lost.
    /// </summary>
    /// <param name="transactionId">The transaction id, which is finished whatever the outcome.</param>
    /// <returns>
    /// True when the writes were installed; false when a key this transaction wrote was committed by another one
    /// after this one began, in which case nothing was written and the work has to be redone on a new snapshot.
    /// </returns>
    public bool TryCommit(long transactionId)
    {
        var transaction = _transactions[transactionId];
        _transactions.Remove(transactionId);

        if (transaction.Pending.Keys.Any(key => LastCommitTime(key) > transaction.Snapshot))
        {
            return false;
        }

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

        return true;
    }

    private long LastCommitTime(string key) =>
        _versions.TryGetValue(key, out var versions) ? versions[^1].CommitTime : 0;

    private sealed class Transaction(long snapshot)
    {
        public long Snapshot { get; } = snapshot;

        public Dictionary<string, string?> Pending { get; } = new(StringComparer.Ordinal);
    }

    private sealed record Version(long CommitTime, string? Value);
}

/// <summary>A two-phase locking manager with growing and shrinking phases.</summary>
public sealed class TwoPhaseLockManager
{
    private readonly Dictionary<string, List<LockEntry>> _locks = new(StringComparer.Ordinal);
    private readonly HashSet<string> _shrinkingTransactions = new(StringComparer.Ordinal);

    /// <summary>Tries to acquire a shared or exclusive lock for a transaction.</summary>
    /// <param name="transaction">The transaction name.</param>
    /// <param name="item">The data item.</param>
    /// <param name="exclusive">Whether an exclusive lock is requested.</param>
    /// <returns>True when the lock was granted immediately.</returns>
    public bool TryAcquire(string transaction, string item, bool exclusive)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(item);
        if (_shrinkingTransactions.Contains(transaction))
        {
            throw new InvalidOperationException("A shrinking transaction cannot acquire new locks.");
        }

        if (!_locks.TryGetValue(item, out var entries))
        {
            entries = [];
            _locks[item] = entries;
        }

        var existing = entries.FirstOrDefault(entry => entry.Transaction == transaction);
        if (existing is not null)
        {
            if (!exclusive || existing.Exclusive)
            {
                return true;
            }

            if (entries.Any(entry => entry.Transaction != transaction))
            {
                return false;
            }

            existing.Exclusive = true;
            return true;
        }

        var conflict = entries.Any(entry =>
            exclusive || entry.Exclusive);
        if (conflict)
        {
            return false;
        }

        entries.Add(new LockEntry(transaction, exclusive));
        return true;
    }

    /// <summary>Releases one lock and enters the shrinking phase for the transaction.</summary>
    /// <param name="transaction">The transaction name.</param>
    /// <param name="item">The data item.</param>
    public void Release(string transaction, string item)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(item);
        _shrinkingTransactions.Add(transaction);
        if (!_locks.TryGetValue(item, out var entries))
        {
            return;
        }

        entries.RemoveAll(entry => entry.Transaction == transaction);
        if (entries.Count == 0)
        {
            _locks.Remove(item);
        }
    }

    /// <summary>Whether the transaction has entered its shrinking phase.</summary>
    /// <param name="transaction">The transaction name.</param>
    /// <returns>True after the first release.</returns>
    public bool IsShrinking(string transaction) => _shrinkingTransactions.Contains(transaction);

    private sealed class LockEntry(string transaction, bool exclusive)
    {
        public string Transaction { get; } = transaction;

        public bool Exclusive { get; set; } = exclusive;
    }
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
