using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.Connectivity;

// Bridges and articulation points both fall out of the same discoveryIndex/lowLink DFS
// StronglyConnectedComponents.cs uses, just over undirected (symmetric) adjacency instead of
// directed - ISuccessors has no directed/undirected distinction, so "undirected" here means
// the same convention MinimumSpanningTree.cs documents for IWeightedSuccessors: the caller
// stores each undirected edge as two directed child-edges, one from each endpoint.
//
// One traversal for both, the same reasoning TreeMetrics.HeightAndSize gives for its own
// combined entry point: an edge (u, child) is a bridge when low[child] > disc[u] (nothing in
// child's subtree reaches back to u or earlier), and u is an articulation point when some
// child has low[child] >= disc[u] (u itself, non-root) or u is the DFS root with 2+ DFS-tree
// children - both conditions read the literal same disc/low values produced by the literal
// same recursion, so splitting this into two independently-recursing public methods would
// duplicate correctness-critical low-link math for no savings, since the DFS cost is identical
// either way.
//
// The "don't walk back along the edge just arrived on" parent skip is handled for real, not
// documented away as an unenforced precondition: a symmetric edge back to the immediate parent
// is control flow this DFS actively re-derives every step, so each call tracks whether its one
// legitimate parent-edge skip has already been used - a *second* occurrence of the same parent
// vertex (a parallel edge) is treated as a genuine back edge instead of being silently ignored,
// the standard multigraph-safe low-link technique. "Same parent" is the contract's identity,
// EqualityComparer<TVertex>.Default, not reference equality, so a value vertex is skipped by
// value and a class vertex keeps reference identity unless it overrides Equals.
//
// Because a root has no parent edge to skip and a non-root always does, the walk is two methods
// rather than one carrying a "has parent" flag: VisitRoot and VisitChild. The steps both share -
// folding a back edge's discovery index into the node, recursing on an undiscovered child, and
// adding a bridge - are helpers, so the two loops differ only where the algorithm does.
//
// The adjacency arrives as a TSuccessors value and the roots as a vertex universe, so a graph
// that carries its context or whose vertices are values reaches the same body; the static
// overloads hand it default(StaticGraphSuccessors<...>).
//
// The four pieces of per-call mutable state (discoveryIndex, lowLink, bridges,
// articulationPoints) are bundled into one record rather than threaded as separate parameters,
// the same shape StronglyConnectedComponents.cs's own TarjanState uses and for the same
// reason - it keeps every recursive helper under this gate's check-parameter-count limit.
/// <summary>Bridges and articulation points of an undirected graph stored as symmetric adjacency.</summary>
public static class BridgesAndArticulationPoints
{
    private const int MinimumRootChildrenForArticulation = 2;

    /// <summary>Finds every bridge and articulation point, in <c>TOrder</c>'s child order.</summary>
    /// <param name="nodes">At least one node from every component to search.</param>
    /// <returns>Each bridge once, as its two ends, and each articulation point once, in no promised order.</returns>
    public static (List<(TNode A, TNode B)> Bridges, List<TNode> ArticulationPoints) Find<
        TNode, TTopology, TChildren, TOrder, TOrderedChildren>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => FindCore<TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren>(
            default, nodes);

    // In the topology's own child order.
    /// <summary>Finds every bridge and articulation point, in the topology's own child order.</summary>
    /// <param name="nodes">At least one node from every component to search.</param>
    /// <returns>Each bridge once, as its two ends, and each articulation point once, in no promised order.</returns>
    public static (List<(TNode A, TNode B)> Bridges, List<TNode> ArticulationPoints) Find<TNode, TTopology, TChildren>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Find<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(nodes);

    /// <summary>Finds every bridge and articulation point of a graph universe, in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>Each bridge once, as its two ends, and each articulation point once, in no promised order.</returns>
    public static (List<(TVertex A, TVertex B)> Bridges, List<TVertex> ArticulationPoints) Find<
        TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => FindCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
            successors, Enumerate<TVertex, TVertices>(vertices));

    // In the topology's own child order.
    /// <summary>Finds every bridge and articulation point of a graph universe, in the topology's own child order.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>Each bridge once, as its two ends, and each articulation point once, in no promised order.</returns>
    public static (List<(TVertex A, TVertex B)> Bridges, List<TVertex> ArticulationPoints) Find<
        TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Find<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(
            successors, vertices);

    private static (List<(TVertex A, TVertex B)> Bridges, List<TVertex> ArticulationPoints) FindCore<
        TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, IEnumerable<TVertex> nodes)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var state = new LowLinkState<TVertex>(new(), new(), new(), new());

        foreach (var node in nodes)
        {
            if (!state.DiscoveryIndex.ContainsKey(node))
            {
                VisitRoot<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, node, state);
            }
        }

        return (state.Bridges, [.. state.ArticulationPoints]);
    }

    // A component's root: no parent edge to skip, and its own articulation test counts its
    // DFS-tree children instead of comparing a low-link with a parent's discovery index.
    private static void VisitRoot<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root, LowLinkState<TVertex> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        Initialize(root, state);

        var dfsTreeChildCount = 0;
        var children = TOrder.Apply(successors.Successors(root));

        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);

            if (TryFoldBackEdge(state, root, child))
            {
                continue;
            }

            VisitTreeEdge<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, root, child, state);
            dfsTreeChildCount++;
        }

        if (dfsTreeChildCount >= MinimumRootChildrenForArticulation)
        {
            state.ArticulationPoints.Add(root);
        }
    }

    // A non-root vertex, whose one legitimate parent edge is skipped the first time it appears;
    // a second appearance is a parallel edge and is folded in as the back edge it is.
    private static void VisitChild<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex node, TVertex parent, LowLinkState<TVertex> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        Initialize(node, state);

        var skippedParentEdge = false;
        var children = TOrder.Apply(successors.Successors(node));

        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);

            if (!skippedParentEdge && EqualityComparer<TVertex>.Default.Equals(child, parent))
            {
                skippedParentEdge = true;
                continue;
            }

            if (TryFoldBackEdge(state, node, child))
            {
                continue;
            }

            VisitTreeEdge<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, node, child, state);

            if (state.LowLink[child] >= state.DiscoveryIndex[node])
            {
                state.ArticulationPoints.Add(node);
            }
        }
    }

    // A child already discovered is reached by a back edge: its discovery index can lower the
    // node's low-link. True means it was discovered and handled here.
    private static bool TryFoldBackEdge<TVertex>(LowLinkState<TVertex> state, TVertex node, TVertex child)
        where TVertex : notnull
    {
        if (!state.DiscoveryIndex.TryGetValue(child, out var childIndex))
        {
            return false;
        }

        state.LowLink[node] = Math.Min(state.LowLink[node], childIndex);
        return true;
    }

    // An undiscovered child is a DFS-tree edge: recurse, fold its low-link in, and record the
    // edge as a bridge when nothing below the child reaches back to the node.
    private static void VisitTreeEdge<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex node, TVertex child, LowLinkState<TVertex> state)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        VisitChild<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, child, node, state);
        state.LowLink[node] = Math.Min(state.LowLink[node], state.LowLink[child]);

        if (state.LowLink[child] > state.DiscoveryIndex[node])
        {
            state.Bridges.Add((node, child));
        }
    }

    private static void Initialize<TVertex>(TVertex node, LowLinkState<TVertex> state)
        where TVertex : notnull
    {
        var index = state.DiscoveryIndex.Count;
        state.DiscoveryIndex[node] = index;
        state.LowLink[node] = index;
    }

    // A universe's indices are its enumeration: one vertex per index below Count, in its order.
    private static IEnumerable<TVertex> Enumerate<TVertex, TVertices>(TVertices vertices)
        where TVertex : notnull
        where TVertices : struct, IVertices<TVertex>
    {
        for (var index = 0; index < vertices.Count; index++)
        {
            yield return vertices.VertexAt(index);
        }
    }

    private sealed record LowLinkState<TVertex>(
        Dictionary<TVertex, int> DiscoveryIndex,
        Dictionary<TVertex, int> LowLink,
        List<(TVertex A, TVertex B)> Bridges,
        HashSet<TVertex> ArticulationPoints)
        where TVertex : notnull;
}
