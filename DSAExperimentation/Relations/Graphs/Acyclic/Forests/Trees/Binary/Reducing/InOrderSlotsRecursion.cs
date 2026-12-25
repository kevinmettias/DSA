using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Relations.Graphs.Walking;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;

// The one in-order recursion over binary child slots (ARCHITECTURE 3.2): left subtree, node, right
// subtree, Enter firing between the two subtrees and Exit never. Both in-order orders run this body:
// InOrderReduceOrder passes its BinaryTreeSlotsSource and the walk's visit guard, while
// InOrderSlotReduceOrder passes the caller's slot source and UnguardedVisit because its contract is
// tree-only. Each entry point refuses an algebra that needs Exit. A done state stops the walk where it stands, so a search for the k-th key enters k nodes
// and no more.
internal static class InOrderSlotsRecursion<TVertex, TSlots>
    where TVertex : notnull
    where TSlots : struct, IBinaryChildSlots<TVertex>
{
    private const int LeftSlot = BinaryChildSlot.Left;

    private const int RightSlot = BinaryChildSlot.Right;

    private const string PresenceLawMessage = "An in-order walk read a slot whose HasChildIn answered true and whose ChildIn answered null.";

    internal static TState Evaluate<TSource, TGuard, TAlgebra, TState>(
        TVertex root, TState seed, TSource source, TGuard guard)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TGuard : struct, IVisitGuard<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
    {
        EnterOnlyOrder.Admit<TVertex, TState, TAlgebra>();

        if (TAlgebra.StopsEarly)
        {
            return TAlgebra.IsDone(seed)
                ? seed
                : Visit<TSource, TGuard, TAlgebra, TState, AlgebraStopCheck>(root, 0, seed, source, guard);
        }

        return Visit<TSource, TGuard, TAlgebra, TState, NoStopCheck>(root, 0, seed, source, guard);
    }

    internal static TState EvaluateFrom<TSource, TGuard, TAlgebra, TState>(
        IEnumerable<TVertex> roots, TState seed, TSource source, TGuard guard)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TGuard : struct, IVisitGuard<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
    {
        EnterOnlyOrder.Admit<TVertex, TState, TAlgebra>();

        if (TAlgebra.StopsEarly)
        {
            return TAlgebra.IsDone(seed)
                ? seed
                : VisitEach<TSource, TGuard, TAlgebra, TState, AlgebraStopCheck>(roots, seed, source, guard);
        }

        return VisitEach<TSource, TGuard, TAlgebra, TState, NoStopCheck>(roots, seed, source, guard);
    }

    // Each root the guard admits in turn, over the one guard.
    private static TState VisitEach<TSource, TGuard, TAlgebra, TState, TStopCheck>(
        IEnumerable<TVertex> roots, TState state, TSource source, TGuard guard)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TGuard : struct, IVisitGuard<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TStopCheck : struct, IStopCheck
    {
        foreach (var root in roots)
        {
            if (guard.ShouldVisit(root))
            {
                state = Visit<TSource, TGuard, TAlgebra, TState, TStopCheck>(root, 0, state, source, guard);

                if (TStopCheck.IsEnabled && TAlgebra.IsDone(state))
                {
                    return state;
                }
            }
        }

        return state;
    }

    // The left slot's subtree, then the node, then the right slot's; a done state returns at once,
    // and each caller up the recursion checks again after its own left subtree returns. One method,
    // as the fold recursion is: a helper per section would be one more frame per level.
    private static TState Visit<TSource, TGuard, TAlgebra, TState, TStopCheck>(
        TVertex node, int depth, TState state, TSource source, TGuard guard)
        where TSource : struct, IBinaryChildSlotsSource<TVertex, TSlots>
        where TGuard : struct, IVisitGuard<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TStopCheck : struct, IStopCheck
    {
        var slots = source.SlotsOf(node);

        if (slots.HasChildIn(LeftSlot))
        {
            var left = Present(slots, LeftSlot);

            if (guard.ShouldVisit(left))
            {
                state = Visit<TSource, TGuard, TAlgebra, TState, TStopCheck>(left, depth + 1, state, source, guard);

                if (TStopCheck.IsEnabled && TAlgebra.IsDone(state))
                {
                    return state;
                }
            }
        }

        state = TAlgebra.Enter(state, node, depth);

        if (TStopCheck.IsEnabled && TAlgebra.IsDone(state))
        {
            return state;
        }

        if (slots.HasChildIn(RightSlot))
        {
            var right = Present(slots, RightSlot);

            if (guard.ShouldVisit(right))
            {
                return Visit<TSource, TGuard, TAlgebra, TState, TStopCheck>(right, depth + 1, state, source, guard);
            }
        }

        return state;
    }

    // HasChildIn has just answered true, so the read is the child: IBinaryChildSlots' law. A witness
    // that answers null here breaks it, and the walk says so rather than skip a subtree, as
    // ChildSlotsChildren does on the same read.
    private static TVertex Present(TSlots slots, int slot) =>
        slots.ChildIn(slot) is { } child ? child : MissingChild();

    private static TVertex MissingChild() => throw new InvalidOperationException(PresenceLawMessage);
}
