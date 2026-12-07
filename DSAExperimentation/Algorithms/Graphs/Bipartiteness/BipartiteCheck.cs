using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Algorithms.Graphs.Bipartiteness;

// Multi-root BFS 2-coloring: a graph is bipartite iff every edge connects nodes of opposite
// color, which a level-by-level BFS can assign greedily and verify in the same pass - the
// first color conflict found is a definitive "not bipartite," so this returns as soon as one
// appears rather than finishing the walk.
//
// A different property than Connectivity/ConnectedComponents.cs despite the superficial
// resemblance (both are multi-root walks over a successor relation): ConnectedComponents is defined
// by reachability, bipartiteness by 2-colorability - a graph can be one connected component and
// still fail bipartiteness, or be bipartite across many components. That's why this lives in
// its own Bipartiteness/ folder rather than joining Connectivity/ - "one file" alone isn't a
// reason to share a folder, since Ancestry/, Connectivity/, and Paths/ are already single-file
// folders in this repo.
//
// One body over the successor chain (ARCHITECTURE.md §3.2): the adjacency arrives as a TSuccessors
// value and the roots as a vertex universe or a node list, so a graph whose vertices are values
// reaches the same coloring; the static overloads hand it default(StaticGraphSuccessors<...>).
//
// Two unenforced preconditions, the same "wrong answer, never an exception" shape
// TopologicalSort.cs's own header documents: (1) a successor relation has no
// directed/undirected distinction, so this assumes the caller's adjacency is symmetric - an
// asymmetric (directed-only) input can silently produce a meaningless bool, since a color
// conflict is only checked in the direction each edge happens to be walked; (2) the roots must
// include at least one representative per connected component, the same self-discovering
// shape ConnectedComponents.Count relies on (undocumented there, stated explicitly here) - a
// component with no representative among them is never visited or colored at all.
/// <summary>Checks whether an undirected graph, stored as symmetric adjacency, is bipartite.</summary>
public static class BipartiteCheck
{
    /// <summary>Decides whether the nodes' graph is bipartite, in <c>TOrder</c>'s child order.</summary>
    /// <param name="nodes">At least one node from every component to check.</param>
    /// <returns>True when the graph is bipartite, including when there are no nodes; false otherwise.</returns>
    public static bool IsBipartite<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => IsBipartiteCore<TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren>(
            default, nodes);

    // In the topology's own child order.
    /// <summary>Decides whether the nodes' graph is bipartite, in the topology's own child order.</summary>
    /// <param name="nodes">At least one node from every component to check.</param>
    /// <returns>True when the graph is bipartite, including when there are no nodes; false otherwise.</returns>
    public static bool IsBipartite<TNode, TTopology, TChildren>(
        IEnumerable<TNode> nodes)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => IsBipartite<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(nodes);

    /// <summary>Decides whether a graph's universe is bipartite, in <c>TOrder</c>'s child order.</summary>
    /// <param name="successors">The graph's symmetric adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>True when the graph is bipartite, including when the universe is empty; false otherwise.</returns>
    public static bool IsBipartite<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => IsBipartiteCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
            successors, Enumerate<TVertex, TVertices>(vertices));

    // In the topology's own child order.
    /// <summary>Decides whether a graph's universe is bipartite, in the topology's own child order.</summary>
    /// <param name="successors">The graph's symmetric adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <returns>True when the graph is bipartite, including when the universe is empty; false otherwise.</returns>
    public static bool IsBipartite<TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => IsBipartite<TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(
            successors, vertices);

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

    private static bool IsBipartiteCore<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, IEnumerable<TVertex> roots)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var color = new Dictionary<TVertex, bool>();

        foreach (var root in roots)
        {
            if (color.ContainsKey(root))
            {
                continue;
            }

            if (!TryColorComponent<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, root, color))
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryColorComponent<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex root, Dictionary<TVertex, bool> color)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var frontier = new Queue<TVertex>();
        color[root] = false;
        frontier.Enqueue(root);

        while (frontier.Count > 0)
        {
            var vertex = frontier.Dequeue();

            if (!TryColorChildren<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(successors, vertex, color, frontier))
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryColorChildren<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertex vertex, Dictionary<TVertex, bool> color, Queue<TVertex> frontier)
        where TVertex : notnull
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
    {
        var children = TOrder.Apply(successors.Successors(vertex));

        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);

            if (!color.TryGetValue(child, out var childColor))
            {
                color[child] = !color[vertex];
                frontier.Enqueue(child);
            }
            else if (childColor == color[vertex])
            {
                return false;
            }
        }

        return true;
    }
}
