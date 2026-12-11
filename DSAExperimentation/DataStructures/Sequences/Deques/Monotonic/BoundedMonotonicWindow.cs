using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Capabilities.Windows;

namespace DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;

// The monotonic deque's technique over any bounded deque (program S; the intermediate rung of IWindowAggregate the
// frontier audit named): the (position, key) entries MonotonicDeque keeps in its own unbounded circular buffer are
// kept instead in an injected IBoundedDeque, so the storage becomes a configuration - the fixed array BoundedDeque, or
// any growable deque behind CappedDeque's cap - and compare-and-evict can be measured apart from the buffer it was
// written over. It answers the window contract exactly as MonotonicDeque does: Push evicts from the back what the
// arriving key dominates, EvictBefore drops from the front what has slid out, and the front is the extremum.
//
// Composition contract, checked: the injected deque starts empty, and it must hold every entry a push leaves before the
// eviction that follows it - for a fixed window of width w read push-then-evict, w + 1 entries. The window contract has
// no refusal, so a push into a full deque is refused before anything changes: it throws, and the window keeps every key
// it held, rather than evicting dominated keys for an arrival it then cannot keep.
/// <summary>The extremum of a sliding window by compare-and-evict, its entries kept in an injected bounded deque.</summary>
/// <typeparam name="Key">The key type.</typeparam>
/// <typeparam name="TOrder">Which of two keys dominates the other.</typeparam>
/// <typeparam name="TDeque">The bounded deque holding the (position, key) entries.</typeparam>
public sealed class BoundedMonotonicWindow<Key, TOrder, TDeque> : IWindowAggregate<Key>
    where TOrder : struct, IWindowOrder<Key>
    where TDeque : IBoundedDeque<(int Position, Key Key)>
{
    private const string NotEmptyMessage = "The deque must start empty.";
    private const string FullMessage =
        "The deque is full: it must hold every entry a push leaves before the next eviction, the window's width plus one.";

    private readonly TDeque _entries;

    /// <summary>Creates an empty window over an empty bounded deque.</summary>
    /// <param name="entries">The deque the entries are kept in, empty, holding at least the window's width plus one.</param>
    /// <exception cref="ArgumentException"><paramref name="entries"/> is not empty.</exception>
    public BoundedMonotonicWindow(TDeque entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        if (entries.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(entries));
        }

        _entries = entries;
    }

    /// <summary>Appends an entry at the back after evicting every entry whose key it dominates.</summary>
    /// <param name="position">The entry's position, which must not be below any position already pushed.</param>
    /// <param name="key">The entry's key.</param>
    /// <exception cref="InvalidOperationException">The deque is full; the window is left as it was.</exception>
    public void Push(int position, Key key)
    {
        if (_entries.IsFull)
        {
            throw new InvalidOperationException(FullMessage);
        }

        while (_entries.TryPeekBack(out var back) && TOrder.IsDominatedBy(back.Key, key))
        {
            _entries.TryPopBack(out _);
        }

        _ = _entries.TryPushBack((position, key));
    }

    /// <summary>Drops every entry whose position is below <paramref name="firstPosition"/>.</summary>
    /// <param name="firstPosition">The first position still inside the window.</param>
    public void EvictBefore(int firstPosition)
    {
        while (_entries.TryPeekFront(out var front) && front.Position < firstPosition)
        {
            _entries.TryPopFront(out _);
        }
    }

    /// <summary>The window's extremum: the front entry's key, which no later key dominates.</summary>
    /// <param name="aggregate">The extremum, when the window holds a key.</param>
    /// <returns>Whether the window holds a key.</returns>
    public bool TryPeek([MaybeNullWhen(false)] out Key aggregate)
    {
        if (!_entries.TryPeekFront(out var front))
        {
            aggregate = default;

            return false;
        }

        aggregate = front.Key;

        return true;
    }
}
