using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// The tree tier's recursive fold - the one body both RecursiveFoldEvaluation and the
// value-vertex TreeFold entry points run. ITreeSuccessors promises every vertex one
// parent, so nothing is ever met twice and there is nothing to remember: fold the
// children in order, Combine, return. The call stack grows with the tree's depth;
// IterativeFoldEvaluation is the stack-safe alternative for a deep, unbalanced tree.
//
// No memo, and so no IFoldMemo policy: the tier that remembers nothing does not carry
// that axis. A policy is free only when the JIT can inline it, and with a reference-type
// vertex FoldRecursion is shared generic code where each call into a policy goes through a
// runtime lookup; four such calls per node cost the tree tier 40% on FoldTierBenchmarks.
// A value vertex makes this generic code specialized instead, but the tree tier folds
// through this recursion either way.
internal static class TreeFoldRecursion
{
    internal static TResult Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TVertex node, TSuccessors successors, TAlgebra algebra, FoldStack<TResult> stack)
        where TVertex : notnull
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var orderedChildren = TOrder.Apply(successors.Successors(node));
        var start = stack.Top;

        for (var i = 0; i < orderedChildren.Count; i++)
        {
            var childResult = Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
                orderedChildren.Get(i), successors, algebra, stack);
            stack.Push(childResult);
        }

        var result = algebra.Combine(node, stack.Since(start));
        stack.PopTo(start);

        return result;
    }
}
