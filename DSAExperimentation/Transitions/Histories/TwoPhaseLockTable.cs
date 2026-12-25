namespace DSAExperimentation.Transitions.Histories;

/// <summary>How an item is locked.</summary>
public enum LockMode
{
    /// <summary>For reading: any number of transactions may hold it together.</summary>
    Shared = 0,

    /// <summary>For writing: one transaction holds it alone.</summary>
    Exclusive = 1,
}

// Two-phase locking (Eswaran, Gray, Lorie and Traiger, 1976): a transaction takes all its locks before it gives the first
// one back. Then the moments at which transactions hold all their locks put them in an order, and every schedule the
// table lets through has the same conflicts as running them one by one in that order.
//
// The two phases are two types. A growing transaction can take locks and cannot give one back; what StartReleasing
// returns can give them back and has no method that takes one.
/// <summary>Locks on items, held by transactions that take all of theirs before they give any back.</summary>
/// <typeparam name="TItem">The items.</typeparam>
public sealed class TwoPhaseLockTable<TItem>
    where TItem : notnull
{
    private readonly Dictionary<TItem, Dictionary<object, LockMode>> _holders = [];

    /// <summary>Begins a transaction without locks.</summary>
    /// <returns>The transaction, which takes locks.</returns>
    public Growing Begin() => new(this);

    private bool TryLock(object holder, TItem item, LockMode mode)
    {
        if (!_holders.TryGetValue(item, out var holders))
        {
            holders = [];
            _holders[item] = holders;
        }

        var isExclusive = mode == LockMode.Exclusive;

        if (holders.Any(held => held.Key != holder && (isExclusive || held.Value == LockMode.Exclusive)))
        {
            return false;
        }

        holders[holder] = holders.GetValueOrDefault(holder) == LockMode.Exclusive ? LockMode.Exclusive : mode;
        return true;
    }

    private bool Unlock(object holder, TItem item) => _holders.TryGetValue(item, out var holders) && holders.Remove(holder);

    /// <summary>A transaction in its first phase, which takes locks.</summary>
    public sealed class Growing
    {
        private const string ReleasingMessage = "The transaction has started to release its locks and takes no more.";

        private readonly TwoPhaseLockTable<TItem> _table;
        private bool _isReleasing;

        internal Growing(TwoPhaseLockTable<TItem> table) => _table = table;

        /// <summary>Takes a lock, or strengthens one from shared to exclusive, unless another transaction is in the way.</summary>
        /// <param name="item">The item.</param>
        /// <param name="mode">How to lock it.</param>
        /// <returns>True when the transaction now holds the lock.</returns>
        /// <exception cref="InvalidOperationException">The transaction has started to release its locks.</exception>
        public bool TryAcquire(TItem item, LockMode mode)
        {
            RequireGrowing();
            return _table.TryLock(this, item, mode);
        }

        /// <summary>Ends the first phase.</summary>
        /// <returns>The same transaction in its second phase, which holds the locks taken here.</returns>
        /// <exception cref="InvalidOperationException">The first phase has ended already.</exception>
        public Shrinking StartReleasing()
        {
            RequireGrowing();
            _isReleasing = true;
            return new Shrinking(_table, this);
        }

        private void RequireGrowing()
        {
            if (_isReleasing)
            {
                throw new InvalidOperationException(ReleasingMessage);
            }
        }
    }

    /// <summary>A transaction in its second phase, which gives its locks back.</summary>
    public sealed class Shrinking
    {
        private readonly TwoPhaseLockTable<TItem> _table;
        private readonly object _holder;

        internal Shrinking(TwoPhaseLockTable<TItem> table, object holder) => (_table, _holder) = (table, holder);

        /// <summary>Gives a lock back.</summary>
        /// <param name="item">The item.</param>
        /// <returns>True when the transaction held a lock on it.</returns>
        public bool Release(TItem item) => _table.Unlock(_holder, item);
    }
}
