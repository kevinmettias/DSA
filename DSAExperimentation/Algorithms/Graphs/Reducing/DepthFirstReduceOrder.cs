using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// Each entry point reads the algebra's StopsEarly once and picks the walk's stop check from it
// (see IStopCheck), so an algebra that never stops gets the walk with no check in it.
/// <summary>Depth-first reduce order, entering each node before its subtree and exiting it after.</summary>
public readonly struct DepthFirstReduceOrder<TNode> : IReduceOrderStrategy<TNode>
    where TNode : notnull
{
    static TState IReduceOrderStrategy<TNode>.Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        TNode root, TState seed, TSuccessors successors, TGuard guard)
    {
        if (TAlgebra.StopsEarly)
        {
            return TAlgebra.IsDone(seed)
                ? seed
                : DepthFirstWalk.Walk<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, AlgebraStopCheck>(root, 0, seed, successors, guard);
        }

        return DepthFirstWalk.Walk<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, NoStopCheck>(root, 0, seed, successors, guard);
    }

    static TState IReduceOrderStrategy<TNode>.EvaluateFrom<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        IEnumerable<TNode> roots, TState seed, TSuccessors successors, TGuard guard)
    {
        if (TAlgebra.StopsEarly)
        {
            return TAlgebra.IsDone(seed)
                ? seed
                : DepthFirstWalk.WalkEach<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, AlgebraStopCheck>(roots, seed, successors, guard);
        }

        return DepthFirstWalk.WalkEach<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, NoStopCheck>(roots, seed, successors, guard);
    }
}
