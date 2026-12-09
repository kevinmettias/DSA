using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Mechanisms.Allocation;

// The smallest-free rule over any ordered set (program S; a general arm of smallest-free allocation): the released
// numbers in an injected IRemovableOrderedSet, whose minimum is the smallest free number below the counter and whose
// membership answers whether a number was released - no flags, the set's own Has doing their work.
//
// A step costs the injected set's operations: an allocation a minimum and a delete, a release a membership test and an
// insert. Over a balanced tree, a treap or a skip list each is O(log n), expected for the last two; over the sorted
// array an insert or delete shifts O(n) elements, and over the unbalanced search tree a sequence can cost O(n) each.
// The set must start empty - a number already in it would be handed out without ever having been issued - which the
// constructor checks. The universe is SmallestFreeAllocator's: from the first number, 0 or more, through int.MaxValue.
/// <summary>Hands out the smallest whole number not held, its released numbers kept in any ordered set.</summary>
/// <typeparam name="TSet">The ordered set holding the released numbers.</typeparam>
public sealed class OrderedSmallestFreeAllocator<TSet> : ISmallestFreeAllocator
    where TSet : class, IRemovableOrderedSet<int>
{
    private const string NotEmptyMessage = "The ordered set must start empty.";

    private readonly TSet _released;
    private readonly int _first;
    private long _nextFresh;

    /// <summary>Creates the allocator over an empty ordered set, handing out numbers from a first one upward.</summary>
    /// <param name="first">The smallest number it hands out, 0 or more.</param>
    /// <param name="released">The ordered set the released numbers are kept in, empty.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="first"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="released"/> is not empty.</exception>
    public OrderedSmallestFreeAllocator(int first, TSet released)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);
        ArgumentNullException.ThrowIfNull(released);

        if (released.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(released));
        }

        (_first, _nextFresh, _released) = (first, first, released);
    }

    /// <inheritdoc/>
    public bool TryAllocate(out int number)
    {
        if (_released.TryGetMinimum(out number))
        {
            _released.TryDelete(number);
            return true;
        }

        if (_nextFresh > int.MaxValue)
        {
            return false;
        }

        number = (int)_nextFresh++;
        return true;
    }

    /// <inheritdoc/>
    public bool TryRelease(int number)
    {
        if (!IsIssued(number) || _released.Has(number))
        {
            return false;
        }

        _released.Insert(number);
        return true;
    }

    // Handed out at some point: at or above the first number and below the next never-issued one.
    private bool IsIssued(int number) => number >= _first && number < _nextFresh;
}
