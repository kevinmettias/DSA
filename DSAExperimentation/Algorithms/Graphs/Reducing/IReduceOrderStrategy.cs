using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// The traversal-order axis of a reduce, injected as a strategy the same way
// IFoldEvaluationStrategy is for fold - but unlike that one, this is a genuinely
// semantic choice, not a swappable evaluation detail: picking depth-first vs
// breadth-first here can change the result whenever an algebra's Enter/Exit aren't
// order-insensitive (contrast IFoldAlgebra's Combine, which only ever sees a node
// together with its already-folded children, never visit order or timing).
//
// Generic over TGuard rather than fixed to one topology tier, so the same strategy
// (DepthFirstReduceOrder, BreadthFirstReduceOrder) serves both Reduce.Tree and
// Reduce.Graph - the topology-tier split (which guard gets constructed, and which
// topology bound proves it's safe to skip tracking) lives entirely at that
// entry-point layer, not duplicated into a second strategy interface per tier the
// way IGraphReduceTraversalStrategy used to.
//
// The adjacency arrives as a TSuccessors value over a notnull TNode, so the strategy
// reaches the successor capability the same way the walks do; the entry points pass
// default(StaticTreeSuccessors<...>) or default(StaticGraphSuccessors<...>), which is
// still where the tier gate lives. The TNode constraint widened from class to notnull
// so a value vertex can name an order strategy; that is a widening - every existing
// caller already satisfied it.
/// <summary>The order a reduce visits nodes in, a choice that can change its result.</summary>
public interface IReduceOrderStrategy<TNode>
    where TNode : notnull
{
    /// <summary>Reduces from a root in this order, visiting each child the guard admits.</summary>
    /// <param name="root">The node the walk starts at, which it always visits.</param>
    /// <param name="seed">The state before the root is entered.</param>
    /// <param name="successors">The topology's adjacency, as a value.</param>
    /// <param name="guard">Decides, for each child the walk reaches, whether to visit it or skip it.</param>
    /// <returns>The state after the walk's last step.</returns>
    internal static abstract TState Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        TNode root, TState seed, TSuccessors successors, TGuard guard)
        where TSuccessors : struct, ISuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TGuard : struct, IVisitGuard<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>;

    // Several roots at once, each entered only if the guard admits it. What "at once" means is
    // the order's own: breadth-first puts every root at depth 0, so their distances share one
    // frontier, and depth-first walks the roots in turn, a later one skipping what an earlier
    // one reached.
    /// <summary>Reduces every node a set of roots reaches, entering each root the guard admits at depth 0.</summary>
    /// <param name="roots">The nodes to start from.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <param name="successors">The topology's adjacency, as a value.</param>
    /// <param name="guard">Which nodes may still be entered; it sees every root and every child.</param>
    /// <returns>The state after the walk, or the state the algebra called done.</returns>
    internal static abstract TState EvaluateFrom<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        IEnumerable<TNode> roots, TState seed, TSuccessors successors, TGuard guard)
        where TSuccessors : struct, ISuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TGuard : struct, IVisitGuard<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>;
}
