using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.Operations.Aggregation;

namespace DSAExperimentation.Products.Sequences.Deques.Monotonic;

// Compare and evict, over whatever deque holds the entries. MonotonicDeque and BoundedMonotonicWindow differ in the deque
// and in nothing else. A deque handed over as a struct is called directly, which is how MonotonicDeque uses this.
/// <summary>The moves of a window whose entries are kept from the one that dominates down to the newest.</summary>
internal static class MonotonicEntries
{
    /// <summary>Appends an entry at the back after evicting every entry whose key it dominates.</summary>
    /// <typeparam name="Key">The key type.</typeparam>
    /// <typeparam name="TOrder">Which of two keys dominates the other.</typeparam>
    /// <typeparam name="TDeque">The deque that holds the entries.</typeparam>
    /// <param name="entries">The entries, with room for one more.</param>
    /// <param name="position">The entry's position, which must not be below any position already pushed.</param>
    /// <param name="key">The entry's key.</param>
    public static void Push<Key, TOrder, TDeque>(TDeque entries, int position, Key key)
        where TOrder : struct, IWindowOrder<Key>
        where TDeque : IBoundedDeque<(int Position, Key Key)>
    {
        while (entries.TryPeekBack(out var back) && TOrder.IsDominatedBy(back.Key, key))
        {
            entries.TryPopBack(out _);
        }

        _ = entries.TryPushBack((position, key));
    }

    /// <summary>Drops every entry whose position is below <paramref name="firstPosition"/>.</summary>
    /// <typeparam name="Key">The key type.</typeparam>
    /// <typeparam name="TDeque">The deque that holds the entries.</typeparam>
    /// <param name="entries">The entries.</param>
    /// <param name="firstPosition">The first position still inside the window.</param>
    public static void EvictBefore<Key, TDeque>(TDeque entries, int firstPosition)
        where TDeque : IBoundedDeque<(int Position, Key Key)>
    {
        while (entries.TryPeekFront(out var front) && front.Position < firstPosition)
        {
            entries.TryPopFront(out _);
        }
    }

    /// <summary>Reads the front entry's key, which no later key dominates.</summary>
    /// <typeparam name="Key">The key type.</typeparam>
    /// <typeparam name="TDeque">The deque that holds the entries.</typeparam>
    /// <param name="entries">The entries.</param>
    /// <param name="aggregate">The key, when there is an entry.</param>
    /// <returns>Whether there is an entry.</returns>
    public static bool TryPeek<Key, TDeque>(TDeque entries, [MaybeNullWhen(false)] out Key aggregate)
        where TDeque : IBoundedDeque<(int Position, Key Key)>
    {
        var holdsAny = entries.TryPeekFront(out var front);
        aggregate = front.Key;

        return holdsAny;
    }
}
