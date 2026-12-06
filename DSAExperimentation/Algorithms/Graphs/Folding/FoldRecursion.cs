using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.Graphs.Folding;

// The one recursion the memoizing fold tiers run: recall a finished node, open it, fold its
// children in TOrder, Combine, close it. DagFold and CheckedFold differ only in TMemo - what must be
// remembered about nodes already met - so that is the only axis exposed, the way the walk engines
// expose only TGuard. Constrained on the weakest ISuccessors because both tiers share it; the
// tier gate stays at the entry points, each choosing the policy its topology bound has earned. The
// tree tier, which remembers nothing, keeps its own recursion (see TreeFoldRecursion): with a
// reference-type vertex this method is shared generic code, and a policy call is a runtime lookup
// there, not an inlined constant.
//
// The adjacency arrives as a TSuccessors value over a notnull TVertex, so a topology that carries
// its adjacency's context, and a value vertex, reach this recursion; the public entry points pass
// the matching Static...Successors adapter's default value.
//
// It returns TResult rather than a success flag: the JIT never inlines a recursion into itself, so a
// bool/out signature would tax every tree-fold call. A cycle is reported through the policy
// instead. Aborted is a constant false for the tree and DAG policies, so its check after each child
// folds away; under CycleCheckedFold the walk unwinds at once and later siblings are never visited.
// An aborted walk returns the algebra's Empty, which means nothing there - CheckedFold reads failure
// from Aborted - but is a real TResult, so no null is ever promised away.
//
// One method, deliberately, though it reads as four steps: each helper split out of it would be
// another frame per level of the recursion. The old CheckedFold spent three frames per level and
// overflowed the stack on a 3,000-node chain; this runs one.
internal static class FoldRecursion
{
    internal static TResult Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TMemo, TAlgebra, TResult>(
        TVertex node, TSuccessors successors, TMemo memo, TAlgebra algebra, FoldStack<TResult> stack)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TMemo : struct, IFoldMemo<TVertex, TResult>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        if (memo.TryRecall(node, out var recalled))
        {
            return recalled;
        }

        if (!memo.TryOpen(node))
        {
            return algebra.Empty;
        }

        var orderedChildren = TOrder.Apply(successors.Successors(node));
        var start = stack.Top;

        for (var i = 0; i < orderedChildren.Count; i++)
        {
            var childResult = Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TMemo, TAlgebra, TResult>(
                orderedChildren.Get(i), successors, memo, algebra, stack);

            if (memo.Aborted)
            {
                stack.PopTo(start);
                return algebra.Empty;
            }

            stack.Push(childResult);
        }

        var result = algebra.Combine(node, stack.Since(start));
        stack.PopTo(start);
        memo.Close(node, result);

        return result;
    }
}
