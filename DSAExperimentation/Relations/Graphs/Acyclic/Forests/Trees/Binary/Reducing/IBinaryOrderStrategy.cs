using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

// The binary tier's order axis (§21.6 phase 3, P3.2). The tree tier's IReduceOrderStrategy walks a
// successor value's compacted children, which cannot tell a right-only child from a left-only one, so
// an order that needs position - in-order above all - is stated over slots instead: the strategy
// receives the source of each vertex's slot view, the value SlotTreeSuccessors holds for the same
// tree, and reads presence and child by slot through IBinaryChildSlots. Pre-order and post-order need no
// strategy here; they are the tree tier's depth-first Enter and Exit over the compacted slots.
//
// The binary tier has no visit guard: the source must present a tree - no cycle and no shared child -
// which holds by validation for a BinaryTreeForm's slots and by the caller's precondition for a
// hand-wired BinaryTreeNode (D15), as InOrderReduceOrder documents for the dedicated node.
/// <summary>The order a binary reduce visits nodes in, read by slot so a child's position is kept.</summary>
/// <typeparam name="TVertex">A node of the tree.</typeparam>
/// <typeparam name="TSlots">One node's slot view.</typeparam>
public interface IBinaryOrderStrategy<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    /// <summary>Reduces the tree under a root in this order.</summary>
    /// <param name="root">The node the walk starts at, which it always visits.</param>
    /// <param name="seed">The state before the first node is entered.</param>
    /// <param name="source">Makes each node's slot view.</param>
    /// <returns>The state after the walk's last step.</returns>
    internal static abstract TState Evaluate<TSource, TAlgebra, TState>(TVertex root, TState seed, TSource source)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>;

    /// <summary>Reduces the trees under several roots in turn, threading one state through all of them.</summary>
    /// <param name="roots">The trees' roots, each entered at depth 0; they must share no node.</param>
    /// <param name="seed">The state before the first node is entered.</param>
    /// <param name="source">Makes each node's slot view.</param>
    /// <returns>The state after the walk's last step.</returns>
    internal static abstract TState EvaluateFrom<TSource, TAlgebra, TState>(
        IEnumerable<TVertex> roots, TState seed, TSource source)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>;
}
