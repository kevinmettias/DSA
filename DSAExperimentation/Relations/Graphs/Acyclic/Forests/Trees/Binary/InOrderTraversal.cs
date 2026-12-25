using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// In-order for a caller that wants to be called at each node and has no result to thread. It is a reduce by slot whose state
// is the hooks, so it is the walk that InOrderSlotReduceOrder makes and no second one. A compacted IChildren view cannot
// give this order, because it loses which side a lone child is on (see BinaryTreeChildren).
//
// The hooks are kept in one object while the walk runs. Every visit then acts on the one value that Walk hands back, and a
// hook with many fields is not copied at each level.
//
// No graph-tier counterpart (no WalkGraph, no visited-tracking): in-order has no defined meaning without unique ancestry.
/// <summary>In-order traversal of a binary tree: left subtree, then node, then right subtree.</summary>
public static class InOrderTraversal
{
    /// <summary>
    /// Calls a hook on every node of a binary tree, each after its left subtree and before its right.
    /// </summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <param name="hooks">
    /// The hook to call, passed by value, so state it holds by value must be read from the returned copy.
    /// </param>
    /// <returns>The hook every visit acted on, unchanged when <paramref name="root"/> is null.</returns>
    public static THooks Walk<TValue, THooks>(BinaryTreeNode<TValue>? root, THooks hooks)
        where THooks : struct, IInOrderHooks<TValue>
        => WalkBySlot<BinaryTreeSlotsSource<TValue>, BinaryTreeSlots<TValue>, TValue, THooks>(default, root, hooks);

    /// <summary>
    /// Calls a hook on every node of a binary tree, each after its right subtree and before its left: the order of
    /// <see cref="Walk"/> from its end.
    /// </summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <param name="hooks">
    /// The hook to call, passed by value, so state it holds by value must be read from the returned copy.
    /// </param>
    /// <returns>The hook every visit acted on, unchanged when <paramref name="root"/> is null.</returns>
    public static THooks WalkBackwards<TValue, THooks>(BinaryTreeNode<TValue>? root, THooks hooks)
        where THooks : struct, IInOrderHooks<TValue>
        => WalkBySlot<
            MirroredSlotsSource<BinaryTreeNode<TValue>, BinaryTreeSlots<TValue>, BinaryTreeSlotsSource<TValue>>,
            MirroredSlots<BinaryTreeNode<TValue>, BinaryTreeSlots<TValue>>, TValue, THooks>(default, root, hooks);

    private static THooks WalkBySlot<TSource, TSlots, TValue, THooks>(TSource source, BinaryTreeNode<TValue>? root, THooks hooks)
        where TSource : struct, IBinaryChildSlotsSource<BinaryTreeNode<TValue>, TSlots>
        where TSlots : struct, IBinaryChildSlots<BinaryTreeNode<TValue>>
        where THooks : struct, IInOrderHooks<TValue>
        => root is null
            ? hooks
            : Reduce.Binary<
                TSource, BinaryTreeNode<TValue>, TSlots, InOrderSlotReduceOrder<BinaryTreeNode<TValue>, TSlots>,
                CallHooks<TValue, THooks>, Held<THooks>>(source, root, new(hooks)).Hooks;

    private sealed class Held<THooks>(THooks hooks)
    {
        public THooks Hooks = hooks;
    }

    private readonly struct CallHooks<TValue, THooks> : IReduceAlgebra<BinaryTreeNode<TValue>, Held<THooks>>
        where THooks : struct, IInOrderHooks<TValue>
    {
        public static Held<THooks> Seed => new(default);

        public static Held<THooks> Enter(Held<THooks> state, BinaryTreeNode<TValue> node, int depth)
        {
            state.Hooks.Visit(node, depth);
            return state;
        }
    }
}
