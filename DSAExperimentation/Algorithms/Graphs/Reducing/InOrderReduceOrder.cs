using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Reducing;

namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// The third order a reduce walks in, beside depth-first and breadth-first: in-order - the left
// subtree, then the node, then the right subtree - the order a binary search tree holds its keys in.
// In-order needs a node's left and right, which a compacted IChildren view does not keep (see
// BinaryTreeChildren), so it reads the node's two slots through BinaryTreeSlots and leaves the
// topology the reduce entry point names unused beyond the tier it proves. The shared slots recursion
// (InOrderSlotsRecursion) keeps the one body this order shares with InOrderSlotReduceOrder; this type
// supplies BinaryTreeSlotsSource and the walk's visit guard. Enter fires at the in-order moment,
// between the two subtrees, and Exit never, the way breadth-first fires Enter alone, so both refuse an
// algebra that needs Exit. A done state stops the walk where it stands, so a search for the k-th key enters k nodes and no more.
//
// DataStructures' InOrderTraversal walks the same order for BinarySearchTree's own use, and stays
// there: the layering lets DataStructures read no Reducing type, and its hooks observe a whole walk.
// Stopping early belongs to a reduce's state, so an arm that can stop uses this. Each entry point
// picks the walk's stop check from the algebra's StopsEarly, as DepthFirstReduceOrder does.
/// <summary>Walks a binary tree in-order - left subtree, node, right subtree - entering each node between its subtrees.</summary>
public readonly struct InOrderReduceOrder<TValue> : IReduceOrderStrategy<BinaryTreeNode<TValue>>
{
    static TState IReduceOrderStrategy<BinaryTreeNode<TValue>>.Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        BinaryTreeNode<TValue> root, TState seed, TSuccessors successors, TGuard guard) =>
        InOrderSlotsRecursion<BinaryTreeNode<TValue>, BinaryTreeSlots<TValue>>.Evaluate<BinaryTreeSlotsSource<TValue>, TGuard, TAlgebra, TState>(
            root, seed, new(), guard);

    static TState IReduceOrderStrategy<BinaryTreeNode<TValue>>.EvaluateFrom<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        IEnumerable<BinaryTreeNode<TValue>> roots, TState seed, TSuccessors successors, TGuard guard) =>
        InOrderSlotsRecursion<BinaryTreeNode<TValue>, BinaryTreeSlots<TValue>>.EvaluateFrom<BinaryTreeSlotsSource<TValue>, TGuard, TAlgebra, TState>(
            roots, seed, new(), guard);
}
