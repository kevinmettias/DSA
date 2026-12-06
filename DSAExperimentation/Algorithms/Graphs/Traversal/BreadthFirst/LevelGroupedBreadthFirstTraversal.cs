using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Traversal.BreadthFirst;

// Genuinely distinct from BreadthFirstTraversal, not just a
// convenience wrapper over it: this buffers an entire depth before firing, since a
// level isn't known to be complete until every node at that depth has been
// discovered. Shares BreadthFirstWalk's frontier computation (NextLevel) rather than
// reimplementing the enqueue/dequeue mechanics - the two differ only in what happens
// to a level once it's known: BreadthFirstWalk steps through it node by node, this
// fires once for the whole buffered list.
/// <summary>A breadth-first walk over a tree that hands a hook each whole level at once.</summary>
public static class LevelGroupedBreadthFirstTraversal
{
    /// <summary>
    /// Walks a tree one level at a time in <c>TOrder</c>'s child order, starting from the given hook value.
    /// </summary>
    /// <param name="root">The node to start from, or <c>null</c> for an empty tree.</param>
    /// <param name="hooks">The hook value the walk starts from.</param>
    /// <returns>
    /// The hook value the walk finished with, or <paramref name="hooks"/> unchanged when <paramref
    /// name="root"/> is <c>null</c>.
    /// </returns>
    public static THooks Walk<TNode, TTopology, TChildren, TOrder, TOrderedChildren, THooks>(TNode? root, THooks hooks)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where THooks : struct, ILevelGroupedHooks<TNode>
        => root is null
            ? hooks
            : WalkLevels<
                TNode, StaticTreeSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren, THooks>(
                root, hooks, default);

    // In the topology's own child order.
    /// <summary>
    /// Walks a tree one level at a time in the topology's own child order, starting from the given hook value.
    /// </summary>
    /// <param name="root">The node to start from, or <c>null</c> for an empty tree.</param>
    /// <param name="hooks">The hook value the walk starts from.</param>
    /// <returns>
    /// The hook value the walk finished with, or <paramref name="hooks"/> unchanged when <paramref
    /// name="root"/> is <c>null</c>.
    /// </returns>
    public static THooks Walk<TNode, TTopology, TChildren, THooks>(TNode? root, THooks hooks)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where THooks : struct, ILevelGroupedHooks<TNode>
        => Walk<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren, THooks>(root, hooks);

    // The value-vertex overloads: the topology arrives as a value over a notnull vertex.
    /// <summary>Walks a tree held as a topology value one level at a time in <c>TOrder</c>'s child order, from the given hook value.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="hooks">The hook value the walk starts from.</param>
    /// <returns>The hook value the walk finished with.</returns>
    public static THooks Walk<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, THooks>(
        TSuccessors successors, TVertex root, THooks hooks)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where THooks : struct, ILevelGroupedHooks<TVertex>
        => WalkLevels<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, THooks>(root, hooks, successors);

    // In the topology's own child order.
    /// <summary>Walks a tree held as a topology value one level at a time in the topology's own child order, from the given hook value.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="hooks">The hook value the walk starts from.</param>
    /// <returns>The hook value the walk finished with.</returns>
    public static THooks Walk<TSuccessors, TVertex, TChildren, THooks>(
        TSuccessors successors, TVertex root, THooks hooks)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where THooks : struct, ILevelGroupedHooks<TVertex>
        => Walk<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, THooks>(
            successors, root, hooks);

    // The one level loop both the static-witness and the value-vertex entry points run.
    private static THooks WalkLevels<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, THooks>(
        TVertex root, THooks hooks, TSuccessors successors)
        where TVertex : notnull
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where THooks : struct, ILevelGroupedHooks<TVertex>
    {
        var currentLevel = new List<TVertex> { root };
        var depth = 0;

        while (currentLevel.Count > 0)
        {
            hooks.OnLevel(currentLevel, depth);

            currentLevel = BreadthFirstWalk.NextLevel<
                TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, UnguardedVisit<TVertex>>(
                currentLevel, successors, default);
            depth++;
        }

        return hooks;
    }
}
