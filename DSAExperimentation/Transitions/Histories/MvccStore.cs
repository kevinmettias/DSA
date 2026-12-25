namespace DSAExperimentation.Transitions.Histories;

// Every commit adds a version and none is overwritten, so a transaction that began earlier still finds what it began
// with. The store is touched only through a transaction, and a transaction is an object and not a number, so nothing
// can be read or written outside of one and no made-up number can stand for one.
/// <summary>A key-value store that keeps every version, read and written by transactions that each see one moment.</summary>
/// <typeparam name="TKey">The keys.</typeparam>
/// <typeparam name="TValue">The values.</typeparam>
public sealed class MvccStore<TKey, TValue>
    where TKey : notnull
{
    private readonly Dictionary<TKey, List<Version>> _versions = [];
    private long _lastCommit;

    /// <summary>Begins a transaction that sees what is committed now.</summary>
    /// <returns>The transaction.</returns>
    public OpenTransaction Begin() => new(this);

    private Version? LastVersionUntil(TKey key, long moment) =>
        _versions.TryGetValue(key, out var versions) ? versions.FindLast(version => version.Moment <= moment) : null;

    private bool TryInstall(IReadOnlyDictionary<TKey, Written> writes, long snapshot)
    {
        if (writes.Keys.Any(key => LastVersionUntil(key, _lastCommit)?.Moment > snapshot))
        {
            return false;
        }

        _lastCommit++;

        foreach (var (key, written) in writes)
        {
            if (!_versions.TryGetValue(key, out var versions))
            {
                versions = [];
                _versions[key] = versions;
            }

            versions.Add(new Version(_lastCommit, written));
        }

        return true;
    }

    // What a transaction leaves at a key: a value, or nothing after a delete.
    private readonly record struct Written(bool IsPresent, TValue Value);

    private sealed record Version(long Moment, Written Written);

    /// <summary>A transaction that has not been finished.</summary>
    public sealed class OpenTransaction
    {
        private const string FinishedMessage = "The transaction is finished: begin another one.";

        private readonly MvccStore<TKey, TValue> _store;
        private readonly long _snapshot;
        private readonly Dictionary<TKey, Written> _writes = [];
        private bool _isFinished;

        internal OpenTransaction(MvccStore<TKey, TValue> store) => (_store, _snapshot) = (store, store._lastCommit);

        /// <summary>Reads a key: what this transaction wrote, or else what was committed when it began.</summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value, when there is one.</param>
        /// <returns>True when the transaction sees a value.</returns>
        /// <exception cref="InvalidOperationException">The transaction is finished.</exception>
        public bool TryGet(TKey key, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out TValue value)
        {
            RequireOpen();
            var seen = _writes.TryGetValue(key, out var written)
                ? written
                : _store.LastVersionUntil(key, _snapshot)?.Written ?? default;
            value = seen.Value;
            return seen.IsPresent;
        }

        /// <summary>Writes a value, which others see once the transaction is committed.</summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <exception cref="InvalidOperationException">The transaction is finished.</exception>
        public void Set(TKey key, TValue value)
        {
            RequireOpen();
            _writes[key] = new Written(true, value);
        }

        /// <summary>Deletes a key, which others see once the transaction is committed.</summary>
        /// <param name="key">The key.</param>
        /// <exception cref="InvalidOperationException">The transaction is finished.</exception>
        public void Delete(TKey key)
        {
            RequireOpen();
            _writes[key] = default;
        }

        /// <summary>
        /// Finishes the transaction. Its writes are kept unless it lost a write-write conflict: the first of two
        /// concurrent writers of a key to commit wins, and the other writes nothing, so that no update is lost.
        /// </summary>
        /// <returns>
        /// True when the writes were kept; false when another transaction committed one of the same keys after this one
        /// began, in which case the work has to be done again in a new one.
        /// </returns>
        /// <exception cref="InvalidOperationException">The transaction is finished already.</exception>
        public bool TryCommit()
        {
            RequireOpen();
            _isFinished = true;
            return _store.TryInstall(_writes, _snapshot);
        }

        private void RequireOpen()
        {
            if (_isFinished)
            {
                throw new InvalidOperationException(FinishedMessage);
            }
        }
    }
}
