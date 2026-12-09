using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.DataStructures.Sequences.Arrays;

// The ordered set in a sorted array (program S; the problem-minimal arm of IRemovableOrderedSet): the members in one
// list kept in order, membership a binary search, the extremes its two ends, and an insertion or deletion a shift of
// everything after its place - O(log n) to find, O(n) to change, O(1) for the extremes, and no node, link or balance.
// It wins while the set is small enough that a shift is a few cache lines, and the benchmark says where that stops.
/// <summary>A set of distinct values kept in a sorted array.</summary>
/// <typeparam name="TValue">The value type, ordered by its own comparison.</typeparam>
public sealed class SortedArraySet<TValue> : IRemovableOrderedSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly List<TValue> _values = [];

    /// <inheritdoc/>
    public int Count => _values.Count;

    /// <inheritdoc/>
    public void Insert(TValue value)
    {
        var position = _values.BinarySearch(value);

        if (position < 0)
        {
            _values.Insert(~position, value);
        }
    }

    /// <inheritdoc/>
    public bool Has(TValue value) => _values.BinarySearch(value) >= 0;

    /// <inheritdoc/>
    public bool TryDelete(TValue value)
    {
        var position = _values.BinarySearch(value);

        if (position < 0)
        {
            return false;
        }

        _values.RemoveAt(position);
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value)
    {
        if (_values.Count == 0)
        {
            // presumption: allow -- value is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            value = default!;
            return false;
        }

        value = _values[0];
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value)
    {
        if (_values.Count == 0)
        {
            // presumption: allow -- value is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            value = default!;
            return false;
        }

        value = _values[^1];
        return true;
    }
}
