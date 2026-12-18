using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees;

// The consumer the right-to-left binary tree contract is written for (program S; the owner's directive of
// 2026-12-08): two readings that use what IRightToLeftBinaryTree promises and nothing more, written once and
// run unchanged over every implementation of it - the positional graph configured as a right-to-left binary
// tree, the binary bounded tree with its order bound, and the dedicated tree - whatever machinery each keeps.
// RightSide takes the first vertex it meets on each level as the rightmost, which only the right-to-left
// guarantee allows without asking which child is which; ReverseInOrder visits right subtree, vertex, left
// subtree through the slots, which only the binary guarantee allows.
/// <summary>Readings of a right-to-left binary tree that rely on its contract alone.</summary>
public static class RightToLeftBinaryTreeViews
{
    /// <summary>The rightmost vertex of each level, from the root down: the tree as seen from its right side.</summary>
    /// <typeparam name="TTree">The tree.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">A vertex's children view, right child first.</typeparam>
    /// <typeparam name="TSlots">A vertex's two slots.</typeparam>
    /// <param name="tree">The tree.</param>
    /// <param name="root">The root to read from.</param>
    /// <returns>One vertex per level, the rightmost, top level first.</returns>
    public static List<TVertex> RightSide<TTree, TVertex, TChildren, TSlots>(TTree tree, TVertex root)
        where TTree : struct, IRightToLeftBinaryTree<TVertex, TChildren, TSlots>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSlots : struct, IBinaryChildSlots<TVertex>
    {
        var side = new List<TVertex>();
        var level = new List<TVertex> { root };

        while (level.Count > 0)
        {
            side.Add(level[0]);
            level = NextLevel<TTree, TVertex, TChildren, TSlots>(tree, level);
        }

        return side;
    }

    /// <summary>Every vertex in reverse in-order: right subtree, vertex, left subtree, which reads a search tree descending.</summary>
    /// <typeparam name="TTree">The tree.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TChildren">A vertex's children view, right child first.</typeparam>
    /// <typeparam name="TSlots">A vertex's two slots.</typeparam>
    /// <param name="tree">The tree.</param>
    /// <param name="root">The root to read from.</param>
    /// <returns>Every vertex reached from the root, in reverse in-order.</returns>
    public static List<TVertex> ReverseInOrder<TTree, TVertex, TChildren, TSlots>(TTree tree, TVertex root)
        where TTree : struct, IRightToLeftBinaryTree<TVertex, TChildren, TSlots>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSlots : struct, IBinaryChildSlots<TVertex>
    {
        var order = new List<TVertex>();
        var pending = new Stack<TVertex>();
        PushRightSpine<TTree, TVertex, TChildren, TSlots>(tree, root, pending);

        while (pending.TryPop(out var vertex))
        {
            order.Add(vertex);
            var slots = tree.SlotsOf(vertex);

            if (slots.HasChildIn(BinaryChildSlot.Left) && slots.ChildIn(BinaryChildSlot.Left) is { } left)
            {
                PushRightSpine<TTree, TVertex, TChildren, TSlots>(tree, left, pending);
            }
        }

        return order;
    }

    // The children of a level's vertices, each vertex's right child first, so the next level reads right to left too.
    // The tree is a successor value already in that order, so the breadth-first walk's frontier builder supplies it.
    private static List<TVertex> NextLevel<TTree, TVertex, TChildren, TSlots>(TTree tree, List<TVertex> level)
        where TTree : struct, IRightToLeftBinaryTree<TVertex, TChildren, TSlots>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSlots : struct, IBinaryChildSlots<TVertex> =>
        BreadthFirstWalk.NextLevel<TVertex, TTree, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, UnguardedVisit<TVertex>>(
            level, tree, default);

    // Pushes a vertex and then each right child below it, so the deepest right vertex is popped first.
    private static void PushRightSpine<TTree, TVertex, TChildren, TSlots>(TTree tree, TVertex vertex, Stack<TVertex> pending)
        where TTree : struct, IRightToLeftBinaryTree<TVertex, TChildren, TSlots>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TSlots : struct, IBinaryChildSlots<TVertex>
    {
        pending.Push(vertex);
        var slots = tree.SlotsOf(vertex);

        while (slots.HasChildIn(BinaryChildSlot.Right) && slots.ChildIn(BinaryChildSlot.Right) is { } right)
        {
            pending.Push(right);
            slots = tree.SlotsOf(right);
        }
    }
}
