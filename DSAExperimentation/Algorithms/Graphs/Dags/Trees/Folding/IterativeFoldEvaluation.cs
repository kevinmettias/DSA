using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;

// Discovers every node breadth-first (an explicit queue, not the call stack), then
// combines bottom-up in reverse discovery order. The breadth-first discovery is
// just the mechanism - what this buys you is that it won't stack-overflow on a
// deep, unbalanced tree the way RecursiveFoldEvaluation's recursion can. Per the
// purity caveat on IFoldAlgebra, it produces exactly the same result as
// RecursiveFoldEvaluation for any pure algebra; it's a different way to compute the
// same fold, not a different traversal order in any way a caller can observe.
//
// IFoldEvaluationStrategy's Evaluate takes the tree as a TSuccessors value (ARCHITECTURE.md
// §3.2), and the reference-node Evaluate beside it carries a static witness onto it with
// StaticTreeSuccessors; the discovery helpers below are the engine internals.
/// <summary>Evaluates a tree fold without recursion, so a deep tree cannot overflow the stack.</summary>
public readonly struct IterativeFoldEvaluation<TNode> : IFoldEvaluationStrategy<TNode>
    where TNode : class
{
    public static TResult Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TNode root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
    {
        var state = new DiscoveryState();

        DiscoverNodes<TSuccessors, TChildren, TOrder, TOrderedChildren>(root, successors, state);

        return CombineBottomUp<TAlgebra, TResult>(root, state, algebra);
    }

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

    private static void DiscoverNodes<TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TNode root, TSuccessors successors, DiscoveryState state)
        where TSuccessors : struct, ITreeSuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
    {
        state.Order.Add(root);
        state.Pending.Enqueue(root);

        while (state.Pending.Count > 0)
        {
            DiscoverChildren<TSuccessors, TChildren, TOrder, TOrderedChildren>(
                state.Pending.Dequeue(), successors, state);
        }
    }

    private static void DiscoverChildren<TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TNode node, TSuccessors successors, DiscoveryState state)
        where TSuccessors : struct, ITreeSuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
    {
        var orderedChildren = TOrder.Apply(successors.Successors(node));
        var children = new List<TNode>(orderedChildren.Count);

        for (var i = 0; i < orderedChildren.Count; i++)
        {
            var child = orderedChildren.Get(i);
            state.Order.Add(child);
            children.Add(child);
            state.Pending.Enqueue(child);
        }

        state.ChildrenByNode[node] = children;
    }

    private static TResult CombineBottomUp<TAlgebra, TResult>(TNode root, DiscoveryState state, TAlgebra algebra)
        where TAlgebra : struct, IFoldAlgebra<TNode, TResult>
    {
        var results = new Dictionary<TNode, TResult>();
        var childResults = Array.Empty<TResult>();

        for (var i = state.Order.Count - 1; i >= 0; i--)
        {
            var node = state.Order[i];
            var children = state.ChildrenByNode[node];

            if (children.Count > childResults.Length)
            {
                childResults = new TResult[children.Count];
            }

            for (var j = 0; j < children.Count; j++)
            {
                childResults[j] = results[children[j]];
            }

            var ownChildren = childResults.AsSpan(0, children.Count);
            results[node] = algebra.Combine(node, ownChildren);
        }

        return results[root];
    }

    // Bundles the three collections one breadth-first evaluation thread through, so a
    // traversal step names one state parameter instead of the three collections that make it up.
    private sealed record DiscoveryState
    {
        public Queue<TNode> Pending { get; } = new();
        public List<TNode> Order { get; } = new();
        public Dictionary<TNode, List<TNode>> ChildrenByNode { get; } = new();
    }
}
