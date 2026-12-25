using DSAExperimentation.Algorithms.Sequences.Searching;
using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.DataStructures.Sequences.Sorted;

// An ordered set with no tree (program S; the contiguous arm of IOrderStatisticSet): the members kept in order in
// one array, so a rank is an index - Select is one read and RankOf one binary search - and the minimum and maximum
// are the two ends. What a balanced tree buys back is the update: an insert or a delete here shifts every later
// member, O(n) against the treap's expected O(log n).
/// <summary>An ordered set held as one sorted array, ranked by index.</summary>
/// <typeparam name="TValue">The member type.</typeparam>
public sealed class SortedArraySet<TValue> : IOrderStatisticSet<TValue>
{

    private readonly List<TValue> _members = [];
    private readonly IComparer<TValue> _comparer;

    /// <inheritdoc/>
    public int Count => _members.Count;

    /// <summary>Creates an empty set ordered by the members' default comparer.</summary>
    public SortedArraySet()
        : this(Comparer<TValue>.Default)
    {
    }

    /// <summary>Creates an empty set ordered by a comparer.</summary>
    /// <param name="comparer">The order of the members.</param>
    public SortedArraySet(IComparer<TValue> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        _comparer = comparer;
    }

    /// <inheritdoc/>
    public void Insert(TValue value)
    {
        var at = IndexOf(value);

        if (at < 0)
        {
            _members.Insert(~at, value);
        }
    }

    /// <inheritdoc/>
    public bool Has(TValue value) => IndexOf(value) >= 0;

    /// <inheritdoc/>
    public bool TryDelete(TValue value)
    {
        var at = IndexOf(value);

        if (at < 0)
        {
            return false;
        }

        _members.RemoveAt(at);
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value) => TryRead(0, out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value) => TryRead(_members.Count - 1, out value);

    /// <inheritdoc/>
    public TValue Select(int rank)
    {
        if ((uint)rank >= (uint)_members.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rank), rank, OrderStatisticConstants.RankMessage);
        }

        return _members[rank];
    }

    /// <inheritdoc/>
    public int RankOf(TValue value)
    {
        var at = IndexOf(value);

        if (at >= 0)
        {
            return at;
        }

        return ~at;
    }

    // The library's own search, over the members in place (program Y, proof F): the set is the arm of the family
    // that maintains the order through every change, and it answers with the same bisection as the arm that checks
    // the order, the arm that sorts it and the arm that is promised it. List<TValue>.BinarySearch answered the same
    // question before, with the framework's bisection, which left the family with two searches and one guarantee.
    //
    // The lower bound is the insertion point, and a member is present when the element at that bound compares
    // equal, so the complement convention the callers read is kept: a found member is its index, and an absent one
    // is the complement of where it would go.
    private int IndexOf(TValue value)
    {
        var at = BinarySearch.LowerBound<TValue, ListIndexedSequence<TValue>>(new(_members), value, _comparer);

        return at < _members.Count && _comparer.Compare(_members[at], value) == 0 ? at : ~at;
    }

    private bool TryRead(int index, out TValue value)
    {
        value = default!;

        if (_members.Count == 0)
        {
            return false;
        }

        value = _members[index];
        return true;
    }
}
