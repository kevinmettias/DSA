using System.Numerics;
using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// The dedicated sum Fenwick tree (program S, S3; rung 6 of ARCHITECTURE 21.10's frontier), restoring the
// hand-written low-bit loops §13.13 replaced with the general ParentChain engine: index += index & -index
// up the update tree, index -= index & -index down the query tree, plain addition and subtraction, a
// linear-time build, no group witness and no engine. It replaces FenwickTree configured for Addition under
// IPointAddRangeQuery, against which both are verified.
//
// Its specialization record: replaces FenwickTree<Element, Addition<Element>> under IPointAddRangeQuery; binds the
// algebra to addition and eliminates its witness and the ParentChain evaluation (its parent-step and
// algebra structs); keeps the element type open (any integer type) and the decomposition (the same two implicit
// trees); added guarantee used: subtraction inverts addition, so a range is a difference of prefixes;
// removed operations: the engine's calls per step; resource change: none in storage (n + 1 slots), and an
// O(n) build where the general tree adds each element, O(n log n); proof obligation: slot i holds the sum
// of the elements in (i - lowbit(i), i], kept by Add and established by the build's carry to the parent.
// Evidence is the shared contract suite; measurement waits for item M.
/// <summary>A Fenwick tree dedicated to point additions and range sums, its low-bit loops written by hand.</summary>
/// <typeparam name="Element">An integer type: a range is a difference of prefixes, which needs exact sums.</typeparam>
public sealed class SumFenwickTree<Element> : IPointAddRangeQuery<Element>
    where Element : IBinaryInteger<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the sum Fenwick tree.";
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the sum Fenwick tree, or left exceeded right.";

    // One-based: slot i holds the sum of elements i - lowbit(i) + 1 through i; slot 0 is unused.
    private readonly Element[] _slots;
    private readonly int _count;

    /// <inheritdoc/>
    public int Count => _count;

    /// <summary>Creates a tree over a sequence of zeros.</summary>
    /// <param name="count">The sequence's length, at least 0.</param>
    /// <exception cref="ArgumentOutOfRangeException">The length is negative.</exception>
    public SumFenwickTree(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _count = count;
        _slots = new Element[count + 1];
        Array.Fill(_slots, Element.Zero);
    }

    /// <summary>Creates a tree over a sequence, built in linear time by carrying each slot to its parent.</summary>
    /// <param name="initial">The sequence.</param>
    public SumFenwickTree(IReadOnlyList<Element> initial)
        : this(initial.Count)
    {
        for (var slot = 1; slot <= _count; slot++)
        {
            _slots[slot] += initial[slot - 1];
            var parent = slot + (slot & -slot);

            if (parent <= _count)
            {
                _slots[parent] += _slots[slot];
            }
        }
    }

    /// <inheritdoc/>
    public void Add(int index, Element delta)
    {
        RangeBounds.ValidateIndex(index, _count, IndexOutOfBoundsMessage);

        for (var slot = index + 1; slot <= _count; slot += slot & -slot)
        {
            _slots[slot] += delta;
        }
    }

    /// <summary>Sums the elements from the first through a position.</summary>
    /// <param name="index">The last position summed.</param>
    /// <returns>The prefix sum.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The position is outside the sequence.</exception>
    public Element PrefixQuery(int index)
    {
        RangeBounds.ValidateIndex(index, _count, IndexOutOfBoundsMessage);
        return Prefix(index + 1);
    }

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, _count, RangeOutOfBoundsMessage);
        return Prefix(right + 1) - Prefix(left);
    }

    // The sum of the first `length` elements.
    private Element Prefix(int length)
    {
        var sum = Element.Zero;

        for (var slot = length; slot > 0; slot -= slot & -slot)
        {
            sum += _slots[slot];
        }

        return sum;
    }
}
