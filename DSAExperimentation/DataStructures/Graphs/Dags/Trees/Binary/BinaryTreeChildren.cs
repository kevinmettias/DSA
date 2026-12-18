using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

// Computed on demand from Left/Right, not stored as a list - the same on-demand
// shape GridChildren uses for geometry, applied here to two named slots instead of
// four directional offsets. Count/Get compact away null slots (Left-then-Right
// order) so the generic n-ary walkers (DepthFirstTraversal, LevelGroupedBreadthFirst
// Traversal, TreeMetrics, LowestCommonAncestor, AllRootToLeafPaths) never have to
// special-case a missing child - they just see whatever children exist. The compaction
// is ChildSlotCompaction's one implementation, read through BinaryTreeSlots.
//
// That compaction is exactly why InOrderTraversal (DataStructures/BinaryTree/
// InOrderTraversal.cs) does NOT close its generics over this type: compacting away a
// missing Left throws away positional identity. A node with Left=null, Right=X has
// Count=1 and Get(0)=X, indistinguishable from a node whose only child is a Left.
// A traversal that meant "recurse into child 0, visit, recurse into the rest" would
// walk X's whole subtree before visiting the node itself - backwards for every
// right-only node. In-order is fundamentally about slot identity ("before" vs.
// "after"), which this compacted view cannot preserve, so it stays hardwired to
// Left/Right directly instead.
/// <summary>
/// A binary tree node's present children, left before right, so a lone right child sits at position 0.
/// </summary>
/// <param name="node">The node whose Left and Right to present.</param>
public readonly struct BinaryTreeChildren<TValue>(BinaryTreeNode<TValue> node) : IChildren<BinaryTreeNode<TValue>>
{
    private readonly BinaryTreeSlots<TValue> _slots = new(node);

    public int Count => ChildSlotCompaction<BinaryTreeNode<TValue>, BinaryTreeSlots<TValue>>.Count(_slots);

    public BinaryTreeNode<TValue> Get(int index) =>
        ChildSlotCompaction<BinaryTreeNode<TValue>, BinaryTreeSlots<TValue>>.Get(_slots, index);
}
