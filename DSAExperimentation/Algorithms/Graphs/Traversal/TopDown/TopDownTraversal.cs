using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Traversal.TopDown;

// One entry point per topology tier - see Reduce for the reasoning. TopDown keeps
// that gate itself rather than riding Reduce's the way DepthFirstTraversal does: it
// hands each child a state computed from its parent's, which a single threaded
// accumulator cannot express (see ITopDownHooks).
// Depth-first only: there's no BreadthFirst counterpart yet, since every problem
// motivating this primitive (root-to-leaf state) is naturally depth-first, and
// building one speculatively without a real use case would be exactly the kind of
// unjustified plurality this library has been deliberately avoiding.
/// <summary>
/// Depth-first walks whose <see cref="ITopDownHooks{TNode, TState}"/> hand each child a state derived from
/// its parent's.
/// </summary>
public static class TopDownTraversal
{
    /// <summary>
    /// Walks a tree depth-first, visiting each node before its children and entering those in <c>TOrder</c>'s order.
    /// </summary>
    /// <param name="root">The node to start from; null walks nothing.</param>
    /// <param name="initialState">
    /// The root's state, from which <c>THooks.Descend</c> derives every other node's.
    /// </param>
    public static void Walk<TNode, TTopology, TChildren, TOrder, TOrderedChildren, THooks, TState>(
        TNode? root, TState initialState)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where THooks : struct, ITopDownHooks<TNode, TState>
    {
        if (root is null)
        {
            return;
        }

        TopDownWalk.Walk<
            TNode, StaticTreeSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
            UnguardedVisit<TNode>, THooks, TState>(root, initialState, 0, default, default);
    }

    // In the topology's own child order.
    /// <summary>
    /// Walks a tree depth-first, visiting each node before its children and entering those in the topology's own order.
    /// </summary>
    /// <param name="root">The node to start from; null walks nothing.</param>
    /// <param name="initialState">
    /// The root's state, from which <c>THooks.Descend</c> derives every other node's.
    /// </param>
    public static void Walk<TNode, TTopology, TChildren, THooks, TState>(
        TNode? root, TState initialState)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where THooks : struct, ITopDownHooks<TNode, TState>
        => Walk<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            THooks, TState>(
            root, initialState);

    /// <summary>
    /// Walks a graph depth-first, visiting each node it reaches once and entering unvisited children in
    /// <c>TOrder</c>'s order.
    /// </summary>
    /// <param name="root">The node to start from; null walks nothing.</param>
    /// <param name="initialState">
    /// The root's state; any other node gets its state along the first path that reaches it.
    /// </param>
    public static void WalkGraph<TNode, TTopology, TChildren, TOrder, TOrderedChildren, THooks, TState>(
        TNode? root, TState initialState)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where THooks : struct, ITopDownHooks<TNode, TState>
    {
        if (root is null)
        {
            return;
        }

        TopDownWalk.Walk<
            TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
            SetVisitGuard<TNode, HashVertexSet<TNode>>, THooks, TState>(
            root, initialState, 0, default, new SetVisitGuard<TNode, HashVertexSet<TNode>>(new HashVertexSet<TNode>(new HashSet<TNode> { root })));
    }

    // In the topology's own child order.
    /// <summary>
    /// Walks a graph depth-first, visiting each node it reaches once and entering unvisited children in the
    /// topology's order.
    /// </summary>
    /// <param name="root">The node to start from; null walks nothing.</param>
    /// <param name="initialState">
    /// The root's state; any other node gets its state along the first path that reaches it.
    /// </param>
    public static void WalkGraph<TNode, TTopology, TChildren, THooks, TState>(
        TNode? root, TState initialState)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where THooks : struct, ITopDownHooks<TNode, TState>
        => WalkGraph<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            THooks, TState>(
            root, initialState);

    // The value-vertex overloads: the topology arrives as a value over a notnull vertex.
    /// <summary>Walks a tree held as a topology value depth-first, entering children in <c>TOrder</c>'s order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="initialState">The root's state, from which <c>THooks.Descend</c> derives every other vertex's.</param>
    public static void Walk<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, THooks, TState>(
        TSuccessors successors, TVertex root, TState initialState)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where THooks : struct, ITopDownHooks<TVertex, TState>
        => TopDownWalk.Walk<
            TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, UnguardedVisit<TVertex>, THooks, TState>(
            root, initialState, 0, successors, default);

    // In the topology's own child order.
    /// <summary>Walks a tree held as a topology value depth-first, entering children in the topology's own order.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="initialState">The root's state, from which <c>THooks.Descend</c> derives every other vertex's.</param>
    public static void Walk<TSuccessors, TVertex, TChildren, THooks, TState>(
        TSuccessors successors, TVertex root, TState initialState)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where THooks : struct, ITopDownHooks<TVertex, TState>
        => Walk<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, THooks, TState>(
            successors, root, initialState);
}
