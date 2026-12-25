using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// The tree tier's recursive evaluation. ITreeTopology promises every node one parent, so nothing
// is ever met twice and there is nothing to remember: fold the children in order, Combine, return.
// The call stack grows with the tree's depth; IterativeFoldEvaluation is the stack-safe
// alternative for a deep, unbalanced tree.
//
// Its own recursion rather than FoldRecursion's, which the DAG and graph tiers share. A memo
// policy is free only when the JIT can inline it, and with a reference-type vertex FoldRecursion is
// shared generic code, where each call into a policy generic over the vertex goes through a runtime
// lookup instead. Four such calls per node cost
// the tree tier 40% on FoldTierBenchmarks; the tier that remembers nothing does not carry the axis.
// The body lives in TreeFoldRecursion, which the value-vertex TreeFold entry points also run, so
// the tree tier has one recursion rather than a static-witness one and a value one.
//
// It takes any vertex (O8): a reference node arrives through StaticTreeSuccessors, as TreeFold's
// reference-node overloads pass it, and a value vertex through its own successor witness. A type
// over a value vertex cannot name ITreeTopology, whose node is a class, so the reference-node
// convenience is TreeFold's, not this strategy's.
/// <summary>Evaluates a tree fold by recursion, so the call stack grows with the tree's depth.</summary>
public readonly struct RecursiveFoldEvaluation<TVertex> : IFoldEvaluationStrategy<TVertex>
    where TVertex : notnull
{
    public static TResult Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
        => TreeFoldRecursion.Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
            root, successors, algebra, new FoldStack<TResult>());
}
