using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The range family's partially specialized rung (program S, R5; rung 5 of ARCHITECTURE 21.10's frontier):
// the decomposition and evaluation of SumSegmentTree - the iterative bottom-up tree over 2n slots, no
// arena, no recursion, no range action, no fold engine - with the algebra left open as any monoid.
// SegmentTree against SumSegmentTree changes the evaluation and the algebra at once; this sits between
// them, so each elimination can be told apart: SegmentTree to this removes the general machinery with the
// algebra held, this to SumSegmentTree removes the algebra witness with the machinery held.
//
// The one thing a monoid does not grant that SumSegmentTree uses is commutativity: the dedicated tree adds
// a query's left and right boundary slots into one sum in whatever order the loop meets them. Here the
// left boundary is gathered left to right into one part and the right boundary right to left into
// another, and the two are combined once at the end, so the slots are combined in sequence order and a
// non-commutative monoid - permutations composed in turn - reads correctly.
//
// Associativity may hold up to rounding, as a sum of doubles does. A query is then off by at most the bound
// IRoundedMonoid states for the elements in its range, whatever updates came before it.
//
// Its specialization record: replaces SegmentTree<Element, TMonoid>, the point-update configuration, under
// IPointAssignRangeQuery; eliminates the range action, the 4n arena, the midpoint decomposition and the
// BinaryCutFold evaluation; keeps the algebra and the element type open; adds no guarantee beyond the
// monoid's associativity; proof obligation: every slot k below n holds Combine(slot 2k, slot 2k + 1),
// kept by Update's walk to the root, and a query's boundary slots, taken in the order above, cover the
// range in sequence order; resource change: 2n slots instead of 4n, no recursion. Evidence is the shared
// contract suite; measurement waits for item M.
/// <summary>A segment tree over any monoid with point assignment, iterative and bottom-up over 2n slots.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TMonoid">The monoid a range query combines its elements with, in sequence order.</typeparam>
public sealed class BottomUpSegmentTree<Element, TMonoid> : IPointAssignRangeQuery<Element>
    where TMonoid : struct, IRoundedMonoid<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the bottom-up segment tree.";
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the bottom-up segment tree, or left exceeded right.";

    // Each internal slot combines two children, slots 2k and 2k + 1, and the leaves fill the upper half of 2n slots.
    private const int Branching = 2;

    // Slot n + i holds element i; slot k below n holds slots 2k and 2k + 1 combined. Slot 0 is unused.
    private readonly Element[] _slots;

    private readonly int _count;

    /// <inheritdoc/>
    public int Count => _count;

    /// <summary>Creates a tree over a sequence, built bottom-up in linear time.</summary>
    /// <param name="initial">The sequence.</param>
    /// <exception cref="ArgumentNullException"><paramref name="initial"/> is null.</exception>
    public BottomUpSegmentTree(IReadOnlyList<Element> initial)
    {
        ArgumentNullException.ThrowIfNull(initial);
        _count = initial.Count;
        _slots = new Element[Branching * _count];

        for (var index = 0; index < _count; index++)
        {
            _slots[_count + index] = initial[index];
        }

        for (var slot = _count - 1; slot > 0; slot--)
        {
            _slots[slot] = ChildrenOf(slot);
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
            _slots[slot] = ChildrenOf(slot);
        }
    }

    // A slot's two children combined, the left one first.
    private Element ChildrenOf(int slot) => TMonoid.Combine(_slots[Branching * slot], _slots[(Branching * slot) + 1]);

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, _count, RangeOutOfBoundsMessage);
        var leftPart = TMonoid.Identity;
        var rightPart = TMonoid.Identity;

        for (int low = left + _count, high = right + _count + 1; low < high; low >>= 1, high >>= 1)
        {
            if ((low & 1) == 1)
            {
                leftPart = TMonoid.Combine(leftPart, _slots[low++]);
            }

            if ((high & 1) == 1)
            {
                rightPart = TMonoid.Combine(_slots[--high], rightPart);
            }
        }

        return TMonoid.Combine(leftPart, rightPart);
    }
}
