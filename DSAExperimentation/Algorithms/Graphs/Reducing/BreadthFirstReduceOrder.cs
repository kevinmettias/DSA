using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// Each entry point picks the walk's stop check from the algebra's StopsEarly, as
// DepthFirstReduceOrder does, after refusing an algebra that needs Exit.
/// <summary>Breadth-first reduce order, entering nodes level by level; it refuses an algebra that needs Exit.</summary>
public readonly struct BreadthFirstReduceOrder<TNode> : IReduceOrderStrategy<TNode>
    where TNode : notnull
{
    static TState IReduceOrderStrategy<TNode>.Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        TNode root, TState seed, TSuccessors successors, TGuard guard)
    {
        EnterOnlyOrder.Admit<TNode, TState, TAlgebra>();

        if (TAlgebra.StopsEarly)
        {
            return TAlgebra.IsDone(seed)
                ? seed
                : BreadthFirstWalk.Walk<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, AlgebraStopCheck>(root, seed, successors, guard);
        }

        return BreadthFirstWalk.Walk<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, NoStopCheck>(root, seed, successors, guard);
    }

    static TState IReduceOrderStrategy<TNode>.EvaluateFrom<TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState>(
        IEnumerable<TNode> roots, TState seed, TSuccessors successors, TGuard guard)
    {
        EnterOnlyOrder.Admit<TNode, TState, TAlgebra>();

        if (TAlgebra.StopsEarly)
        {
            return TAlgebra.IsDone(seed)
                ? seed
                : BreadthFirstWalk.WalkFrom<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, AlgebraStopCheck>(roots, seed, successors, guard);
        }

        return BreadthFirstWalk.WalkFrom<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TGuard, TAlgebra, TState, NoStopCheck>(roots, seed, successors, guard);
    }
}
