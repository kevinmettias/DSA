using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.Algorithms.Graphs.Dags.Trees.Ancestry;

// Bespoke, like Dijkstra: reuses the topology/children/order contracts for
// adjacency-shape genericity, but is NOT expressed as an IFoldAlgebra. The runtime
// query is no obstacle - an algebra can carry first and second as fields (see
// IFoldAlgebra) - but a fold cannot stop early: every child is folded before Combine
// sees its parent, so a fold would walk the whole subtree beneath first or second,
// where this recursion returns at the match without descending. The answer would be
// the same; the walk below each match would be wasted. Nor is it an IReduceAlgebra.
// A reduce's state can carry first and second, and IsDone can end the walk -
// BreadthFirstDistances.To does both - but IsDone ends the whole walk: it cannot skip
// the subtree below one match and keep walking the rest, and that cut is the point.
// So it does what Dijkstra does: write the recursion directly and close over
// first/second as ordinary parameters, the way any hand-written function would.
//
// The recursion takes the adjacency as an ISuccessors value over a notnull vertex, so a
// value vertex reaches it; the class entry points hand it StaticTreeSuccessors'
// default value. A vertex's identity is EqualityComparer<TVertex>.Default, which for a
// class calls its virtual Equals exactly as the old node.Equals(first) did.
/// <summary>The lowest common ancestor of two tree nodes: the deepest node whose subtree holds both.</summary>
public static class LowestCommonAncestor
{
    // first and second turning up in two different children means this node is where
    // their paths from the root diverge - the LCA. Generalizes past binary trees for
    // free: it's "two different subtrees", not "left and right".
    private const int DivergingSubtreeThreshold = 2;

    /// <summary>Finds two nodes' lowest common ancestor in <c>TOrder</c>'s child order.</summary>
    /// <param name="root">The root of the tree to search.</param>
    /// <param name="first">One node to look for, matched with <c>Equals</c>.</param>
    /// <param name="second">The other node to look for, matched with <c>Equals</c>.</param>
    /// <returns>
    /// Their lowest common ancestor; the one found when only one is in the tree; null when neither is.
    /// </returns>
    public static TNode? Find<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(TNode root, TNode first, TNode second)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
    {
        var (found, node) = Visit<
            TNode, StaticTreeSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren>(
            root, first, second, default);

        return found ? node : null;
    }

    // In the topology's own child order.
    /// <summary>Finds two nodes' lowest common ancestor in the topology's own child order.</summary>
    /// <param name="root">The root of the tree to search.</param>
    /// <param name="first">One node to look for, matched with <c>Equals</c>.</param>
    /// <param name="second">The other node to look for, matched with <c>Equals</c>.</param>
    /// <returns>
    /// Their lowest common ancestor; the one found when only one is in the tree; null when neither is.
    /// </returns>
    public static TNode? Find<TNode, TTopology, TChildren>(TNode root, TNode first, TNode second)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Find<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(root, first, second);

    // The value-vertex overloads: the topology arrives as a value over a notnull vertex,
    // and "not found" is reported by the flag rather than by null.
    /// <summary>Finds two vertices' lowest common ancestor in <c>TOrder</c>'s child order, in a topology held as a value.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always searched.</param>
    /// <param name="first">One vertex to look for, matched with <c>Equals</c>.</param>
    /// <param name="second">The other vertex to look for, matched with <c>Equals</c>.</param>
    /// <returns>
    /// Found together with their lowest common ancestor, or with the one found when only one is in the
    /// tree; not found when neither is.
    /// </returns>
    public static (bool Found, TVertex Node) Find<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root, TVertex first, TVertex second)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(root, first, second, successors);

    // In the topology's own child order.
    /// <summary>Finds two vertices' lowest common ancestor in the topology's own child order, in a topology held as a value.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always searched.</param>
    /// <param name="first">One vertex to look for, matched with <c>Equals</c>.</param>
    /// <param name="second">The other vertex to look for, matched with <c>Equals</c>.</param>
    /// <returns>
    /// Found together with their lowest common ancestor, or with the one found when only one is in the
    /// tree; not found when neither is.
    /// </returns>
    public static (bool Found, TVertex Node) Find<TSuccessors, TVertex, TChildren>(
        TSuccessors successors, TVertex root, TVertex first, TVertex second)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Find<TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(
            successors, root, first, second);

    private static (bool Found, TVertex Node) Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TVertex node, TVertex first, TVertex second, TSuccessors successors)
        where TVertex : notnull
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => IsMatch(node, first) || IsMatch(node, second)
            ? FoundAt(node)
            : FindDivergencePoint<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
                node, first, second, successors);

    private static (bool Found, TVertex Node) FindDivergencePoint<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TVertex node, TVertex first, TVertex second, TSuccessors successors)
        where TVertex : notnull
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var children = TOrder.Apply(successors.Successors(node));

        // When nothing below this node matches, the accompanying vertex is this node itself:
        // the caller reads it only when Found is true, and a real value here needs no
        // default! promise that the compiler cannot check.
        var foundInOneChild = node;
        var found = false;
        var subtreesWithAMatch = 0;

        for (var i = 0; i < children.Count; i++)
        {
            var (childFound, childNode) = Visit<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
                children.Get(i), first, second, successors);

            if (childFound)
            {
                found = true;
                foundInOneChild = childNode;
                subtreesWithAMatch++;
            }
        }

        return subtreesWithAMatch >= DivergingSubtreeThreshold
            ? FoundAt(node)
            : Result(found, foundInOneChild);
    }

    // The vertex found where it stands, reported as found.
    private static (bool Found, TVertex Node) FoundAt<TVertex>(TVertex node)
        where TVertex : notnull
        => (true, node);

    // The one outcome a sibling subtree found, reported with the flag that says whether it did.
    private static (bool Found, TVertex Node) Result<TVertex>(bool found, TVertex node)
        where TVertex : notnull
        => (found, node);

    // A vertex's identity, stated once: the default comparer, which uses IEquatable<TVertex>
    // when the vertex implements it and never boxes such a vertex to reach it.
    private static bool IsMatch<TVertex>(TVertex node, TVertex other)
        where TVertex : notnull
        => EqualityComparer<TVertex>.Default.Equals(node, other);
}
