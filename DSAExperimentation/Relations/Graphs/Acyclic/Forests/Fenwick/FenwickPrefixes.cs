using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// The two walks of a Fenwick tree (ARCHITECTURE.md §13.13): Combine climbs the update tree and Through the query tree, the
// two forests the array holds. Each is a walk up a parent chain (ParentChain) over the tree's parent step
// (FenwickUpdateTreeParent, FenwickQueryTreeParent), with what a node does to the walk as its algebra
// (FenwickCombineAlgebra, FenwickPrefixAlgebra), so the operations are tree walks rather than loops beside a tree witness.
//
// They never take a prefix apart, so a commutative monoid is enough for them. PrefixFenwickTree offers just these;
// FenwickTree asks for a group and gets every range by taking one prefix out of another. Both are O(log n), which rests on
// FenwickArray's constant-time reads and writes (ARCHITECTURE.md §8).
internal readonly struct FenwickPrefixes<Element, TOperation>
    where TOperation : struct, ICommutativeMonoid<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the Fenwick tree.";

    private readonly FenwickArray<Element> _nodes;

    public FenwickPrefixes(int count)
    {
        Count = count;
        _nodes = new FenwickArray<Element>(count);

        for (var oneBasedIndex = 1; oneBasedIndex <= count; oneBasedIndex++)
        {
            _nodes.Set(oneBasedIndex, TOperation.Identity);
        }
    }

    public FenwickPrefixes(IReadOnlyList<Element> initial)
        : this(initial.Count)
    {
        for (var index = 0; index < initial.Count; index++)
        {
            Combine(index, initial[index]);
        }
    }

    public int Count { get; }

    public void Combine(int index, Element value)
    {
        RangeBounds.ValidateIndex(index, Count, IndexOutOfBoundsMessage);

        ParentChain.Reduce(
            index + 1,
            new FenwickUpdateTreeParent(Count),
            new FenwickCombineAlgebra<Element, TOperation>(_nodes),
            value);
    }

    public Element Through(int index)
    {
        RangeBounds.ValidateIndex(index, Count, IndexOutOfBoundsMessage);

        return ParentChain.Reduce(
            index + 1,
            default(FenwickQueryTreeParent),
            new FenwickPrefixAlgebra<Element, TOperation>(_nodes),
            TOperation.Identity);
    }
}
