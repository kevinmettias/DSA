using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.Mechanisms.Allocation;

// The smallest-free rule over any ordered set (program S; a general arm of smallest-free allocation): the released
// numbers in an injected IRemovableOrderedSet, whose minimum is the smallest free number below the counter and whose
// membership answers whether a number was released - no flags, the set's own Has doing their work, at O(log n) a step
// where the heap arms pay O(log n) and an array read.
/// <summary>Hands out the smallest whole number not held, its released numbers kept in any ordered set.</summary>
/// <typeparam name="TSet">The ordered set holding the released numbers.</typeparam>
public sealed class OrderedSmallestFreeAllocator<TSet> : IAllocator<int>
    where TSet : class, IRemovableOrderedSet<int>
{
    private readonly TSet _released;
    private readonly int _first;
    private int _nextFresh;

    /// <summary>Creates the allocator over an empty ordered set, handing out numbers from a first one upward.</summary>
    /// <param name="first">The smallest number it hands out.</param>
    /// <param name="released">The ordered set the released numbers are kept in, empty.</param>
    public OrderedSmallestFreeAllocator(int first, TSet released)
    {
        ArgumentNullException.ThrowIfNull(released);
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

        number = _nextFresh++;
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
