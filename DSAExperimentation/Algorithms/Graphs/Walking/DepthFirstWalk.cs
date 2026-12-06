using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Algorithms.Graphs.Walking;

// The single depth-first engine behind every DFS-shaped consumer: Reduce.Tree and
// Reduce.Graph reach it through DepthFirstReduceOrder, whichever guard they pass in,
// and DepthFirstTraversal reaches it through Reduce, threading its hook as the state.
// A tree-only walk and a graph-safe walk differ by exactly one thing - whether a child needs to be checked against a visited-set
// before being walked - so that's the only axis exposed as a type parameter
// (TGuard); everything else about the recursion is shared. Constrained on the
// weakest ISuccessors rather than ITreeSuccessors since both entry points share
// this engine now; the tree-vs-graph safety gate lives at those entry points
// (which guard they construct), not here. Folding cannot share this: Combine needs
// every child's result at once, as a batch, not one value threaded through
// sequentially, so it keeps its own recursion.
//
// The adjacency arrives as a value, TSuccessors, not a static witness: a topology that
// carries its adjacency's context is passed in beside the guard, and both are structs,
// so each is a constrained direct call. The vertex is TVertex : notnull, so a value
// vertex needs no heap object; the public entry points keep their TNode : class and
// hand this engine the matching Static...Successors adapter's default value.
//
// A state the algebra calls done stops the walk where it stands: no further child is
// entered and no node still open is exited, the same way at every depth. Whether to ask is
// TStopCheck, a type the caller picks from the algebra's StopsEarly (see IStopCheck), so the
// walk of an algebra that never stops carries no check.
internal static class DepthFirstWalk
{
    // Walks each root the guard admits in turn, over the one guard, so a node two roots reach is
    // walked from the first of them only.
    internal static TState WalkEach<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TStep, TState, TStopCheck>(
        IEnumerable<TVertex> roots, TState state, TSuccessors successors, TGuard guard)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TGuard : struct, IVisitGuard<TVertex>
        where TStep : struct, IReduceAlgebra<TVertex, TState>
        where TStopCheck : struct, IStopCheck
    {
        foreach (var root in roots)
        {
            if (guard.ShouldVisit(root))
            {
                state = Walk<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TStep, TState, TStopCheck>(
                    root, 0, state, successors, guard);

                if (TStopCheck.IsEnabled && TStep.IsDone(state))
                {
                    return state;
                }
            }
        }

        return state;
    }

    internal static TState Walk<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TStep, TState, TStopCheck>(
        TVertex node, int depth, TState state, TSuccessors successors, TGuard guard)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TGuard : struct, IVisitGuard<TVertex>
        where TStep : struct, IReduceAlgebra<TVertex, TState>
        where TStopCheck : struct, IStopCheck
    {
        state = TStep.Enter(state, node, depth);

        if (TStopCheck.IsEnabled && TStep.IsDone(state))
        {
            return state;
        }

        var children = TOrder.Apply(successors.Successors(node));

        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);

            if (guard.ShouldVisit(child))
            {
                state = Walk<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TStep, TState, TStopCheck>(
                    child, depth + 1, state, successors, guard);

                if (TStopCheck.IsEnabled && TStep.IsDone(state))
                {
                    return state;
                }
            }
        }

        return TStep.Exit(state, node, depth);
    }
}
