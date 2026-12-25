using System.Numerics;
using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The dedicated sum segment tree (program S, S3; rung 6 of ARCHITECTURE 21.10's frontier), restoring a
// dedicated rung the range family had lost when its forms were merged into the general ones (§13.10): point
// assignment and range sums written directly, the iterative bottom-up tree over 2n slots - leaves at
// n..2n-1, each internal slot the sum of its two children - with no algebra witness, no range action, no
// arena, no recursion and no fold engine. It is §21.10's own example: it replaces SegmentTree configured for
// Addition, and only that configuration, under IPointAssignRangeQuery, against which both are verified.
//
// Its specialization record: replaces SegmentTree<Element, Addition<Element>> under IPointAssignRangeQuery; binds the
// algebra to addition and eliminates its witness, the range action (none), the midpoint decomposition and
// the BinaryCutFold evaluation; keeps the element type open (any INumber); added guarantee used: addition
// is associative and commutative, so a query may sum its left and right boundary slots in either order;
// removed state: the 4n arena and its pending tags; removed operations: the recursive descent and its
// algebra calls; resource change: 2n slots instead of 4n; proof obligation: a slot always holds the sum of
// its leaves, kept by Update's walk to the root, so a query's boundary slots partition the range. Evidence
// is the shared contract suite; measurement waits for item M.
/// <summary>A segment tree dedicated to point assignment and range sums, iterative over 2n slots.</summary>
/// <typeparam name="Element">The numeric element type.</typeparam>
public sealed class SumSegmentTree<Element> : IPointAssignRangeQuery<Element>
    where Element : INumber<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the sum segment tree.";
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the sum segment tree, or left exceeded right.";

    // Each internal slot sums two children, slots 2k and 2k + 1, and the leaves fill the upper half of 2n slots.
    private const int Branching = 2;

    // Slot n + i holds element i; slot k below n holds slots 2k and 2k + 1 summed. Slot 0 is unused.
    private readonly Element[] _slots;
    private readonly int _count;

    /// <inheritdoc/>
    public int Count => _count;

    /// <summary>Creates a tree over a sequence of zeros.</summary>
    /// <param name="count">The sequence's length, at least 0.</param>
    /// <exception cref="ArgumentOutOfRangeException">The length is negative.</exception>
    public SumSegmentTree(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _count = count;
        _slots = new Element[Branching * count];
        Array.Fill(_slots, Element.Zero);
    }

    /// <summary>Creates a tree over a sequence, built bottom-up in linear time.</summary>
    /// <param name="initial">The sequence.</param>
    public SumSegmentTree(IReadOnlyList<Element> initial)
        : this(initial.Count)
    {
        for (var index = 0; index < _count; index++)
        {
            _slots[_count + index] = initial[index];
        }

        for (var slot = _count - 1; slot > 0; slot--)
        {
            _slots[slot] = _slots[Branching * slot] + _slots[(Branching * slot) + 1];
        }
    }

    /// <inheritdoc/>
    public void Update(int index, Element value)
    {
        RangeBounds.ValidateIndex(index, _count, IndexOutOfBoundsMessage);
        var slot = _count + index;
        _slots[slot] = value;

        for (slot >>= 1; slot > 0; slot >>= 1)
        {
            _slots[slot] = _slots[Branching * slot] + _slots[(Branching * slot) + 1];
        }
    }

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, _count, RangeOutOfBoundsMessage);
        var sum = Element.Zero;
        var low = left + _count;
        var high = right + _count + 1;

        while (low < high)
        {
            if ((low & 1) == 1)
            {
                sum += _slots[low++];
            }

            if ((high & 1) == 1)
            {
                sum += _slots[--high];
            }

            low >>= 1;
            high >>= 1;
        }

        return sum;
    }
}
