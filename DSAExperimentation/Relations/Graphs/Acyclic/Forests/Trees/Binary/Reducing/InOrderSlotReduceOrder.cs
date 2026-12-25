using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Walking;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

// In-order over slots: the left slot's subtree, then the node, then the right slot's subtree, Enter
// firing between the two subtrees and Exit never. It is SlotReduceOrder with its open decision made: the
// slots recursion with EnteredBetween, and with UnguardedVisit, since the source must present a tree (see
// IBinaryOrderStrategy), so presence is asked through HasChildIn before ChildIn is read (D35's settled
// shape) and no visited set is kept. InOrderReduceOrder runs the same body for the dedicated
// BinaryTreeNode with the walk's guard; this one takes any slots source, which is what gives a
// value-vertex tree - a BinaryTreeForm's indices - an in-order at all.
/// <summary>Walks a binary tree in-order by slot - left subtree, node, right subtree - entering each node between its subtrees.</summary>
/// <typeparam name="TVertex">A node of the tree.</typeparam>
/// <typeparam name="TSlots">One node's slot view.</typeparam>
public readonly struct InOrderSlotReduceOrder<TVertex, TSlots> : IBinaryOrderStrategy<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    static TState IBinaryOrderStrategy<TVertex, TSlots>.Evaluate<TSource, TAlgebra, TState>(
        TVertex root, TState seed, TSource source) =>
        SlotsRecursion<TVertex, TSlots, EnteredBetween>.Evaluate<TSource, UnguardedVisit<TVertex>, TAlgebra, TState>(
            root, seed, source, default);

    static TState IBinaryOrderStrategy<TVertex, TSlots>.EvaluateFrom<TSource, TAlgebra, TState>(
        IEnumerable<TVertex> roots, TState seed, TSource source) =>
        SlotsRecursion<TVertex, TSlots, EnteredBetween>.EvaluateFrom<TSource, UnguardedVisit<TVertex>, TAlgebra, TState>(
            roots, seed, source, default);
}
