using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;

// The tree tier's recursive evaluation. ITreeTopology promises every node one parent, so nothing
// is ever met twice and there is nothing to remember: fold the children in order, Combine, return.
// The call stack grows with the tree's depth; IterativeFoldEvaluation is the stack-safe
// alternative for a deep, unbalanced tree.
//
// Its own recursion rather than FoldRecursion's, which the DAG and graph tiers share. A memo
// policy is free only when the JIT can inline it, and with a reference-type TNode - every node
// type the public entry points take - FoldRecursion is shared generic code, where each call into a
// policy generic over TNode goes through a runtime lookup instead. Four such calls per node cost
// the tree tier 40% on FoldTierBenchmarks; the tier that remembers nothing does not carry the axis.
// The body lives in TreeFoldRecursion, which the value-vertex TreeFold entry points also run, so
// the tree tier has one recursion rather than a static-witness one and a value one.
/// <summary>Evaluates a tree fold by recursion, so the call stack grows with the tree's depth.</summary>
public readonly struct RecursiveFoldEvaluation<TNode> : IFoldEvaluationStrategy<TNode>
    where TNode : class
{
    public static TResult Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TNode root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => TreeFoldRecursion.Visit<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
            root, successors, algebra, new FoldStack<TResult>());

    // The reference-node entry point: a static witness carried onto the successor chain.
    public static TResult Evaluate<TTopology, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TNode root, TAlgebra algebra)
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
        => Evaluate<StaticTreeSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
            default, root, algebra);
}
