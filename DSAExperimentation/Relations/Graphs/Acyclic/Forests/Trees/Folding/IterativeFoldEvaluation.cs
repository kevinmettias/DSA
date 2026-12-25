using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;

// Discovers every node breadth-first (an explicit queue, not the call stack), then
// combines bottom-up in reverse discovery order. The breadth-first discovery is
// just the mechanism - what this buys you is that it won't stack-overflow on a
// deep, unbalanced tree the way RecursiveFoldEvaluation's recursion can. Per the
// purity caveat on IFoldAlgebra, it produces exactly the same result as
// RecursiveFoldEvaluation for any pure algebra; it's a different way to compute the
// same fold, not a different traversal order in any way a caller can observe. The
// price is storage it allocates per call: the discovery queue and order, a child list per
// node and a result per node in a dictionary - the recursion keeps none of that.
//
// IFoldEvaluationStrategy's Evaluate takes the tree as a TSuccessors value (ARCHITECTURE.md
// §3.2) over any vertex (O8): a reference node arrives through StaticTreeSuccessors, as TreeFold's
// reference-node overloads pass it, and a value vertex through its own successor witness. The
// discovery helpers below are the engine internals.
/// <summary>Evaluates a tree fold without recursion, so a deep tree cannot overflow the stack.</summary>
public readonly struct IterativeFoldEvaluation<TVertex> : IFoldEvaluationStrategy<TVertex>
    where TVertex : notnull
{
    public static TResult Evaluate<TSuccessors, TChildren, TOrder, TOrderedChildren, TAlgebra, TResult>(
        TSuccessors successors, TVertex root, TAlgebra algebra)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var state = new DiscoveryState();

        DiscoverNodes<TSuccessors, TChildren, TOrder, TOrderedChildren>(root, successors, state);

        return CombineBottomUp<TAlgebra, TResult>(root, state, algebra);
    }

    private static void DiscoverNodes<TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TVertex root, TSuccessors successors, DiscoveryState state)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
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
        TVertex node, TSuccessors successors, DiscoveryState state)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var orderedChildren = TOrder.Apply(successors.Successors(node));
        var children = new List<TVertex>(orderedChildren.Count);

        for (var i = 0; i < orderedChildren.Count; i++)
        {
            var child = orderedChildren.Get(i);
            state.Order.Add(child);
            children.Add(child);
            state.Pending.Enqueue(child);
        }

        state.ChildrenByNode[node] = children;
    }

    private static TResult CombineBottomUp<TAlgebra, TResult>(TVertex root, DiscoveryState state, TAlgebra algebra)
        where TAlgebra : struct, IFoldAlgebra<TVertex, TResult>
    {
        var results = new Dictionary<TVertex, TResult>();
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
        public Queue<TVertex> Pending { get; } = new();
        public List<TVertex> Order { get; } = new();
        public Dictionary<TVertex, List<TVertex>> ChildrenByNode { get; } = new();
    }
}
