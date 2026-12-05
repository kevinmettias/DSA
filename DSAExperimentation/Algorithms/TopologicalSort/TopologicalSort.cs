using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.TopologicalSort;

// Kahn's algorithm: repeatedly peel off nodes with no remaining incoming edges. Only
// IGraphTopology is required, not IDagTopology's acyclicity promise, because the
// leftover-in-degree check below *is* the cycle check - the same law CheckedFold already
// resolved this way (see its own doc comment): the caller reached for the untrusted tier
// specifically because it can't vouch for acyclicity, so this has to find out at runtime
// rather than trust a promise. Unlike CheckedFold's recursion-path HashSet, no separate
// cycle-tracking structure is needed here - a cycle announces itself for free as nodes
// whose in-degree never reaches zero.
//
// nodes must enumerate every vertex in the graph, not merely its sources - unlike a
// root-seeded walk (Reduce.Graph, ConnectedComponents.Count) that discovers descendants
// transitively and only needs one representative per component, Kahn's needs each
// vertex's true in-degree before the first node is ever dequeued. There is no
// reverse-adjacency contract anywhere in Graph/Contracts, so nothing here could discover a
// missing ancestor even if it wanted to - this precondition is unenforced, the same shape
// as BinarySearch's sortedness. The two violation directions fail differently, though:
// omitting a descendant self-detects (it's still discovered via its parent's edge,
// inflating sorted past vertices.Count, so TrySort correctly returns false); omitting an
// ancestor does not (nothing forward-reachable from the supplied set points back to it),
// so TrySort returns true with an ordering that silently omits it. A false result
// therefore also doesn't distinguish a true cycle from a caller-omitted descendant - both
// present identically as leftover in-degree.
//
// Which ready node goes first is the algorithm's one freedom, so it is a type argument: TFrontier
// (IReadyFrontier) decides which topological order comes out - FIFO, LIFO or by priority - and the
// overloads without a frontier keep the FIFO queue they always used.
/// <summary>Orders a graph's nodes so each precedes its children, or reports that a cycle prevents it.</summary>
public static class TopologicalSort
{
    /// <summary>
    /// Orders the nodes so each precedes all of its children, releasing each node's children in <c>TOrder</c>'s order.
    /// </summary>
    /// <param name="nodes">
    /// Every node of the graph, not only its sources; a repeat counts once, and a node left out can go
    /// missing from <paramref name="ordering"/> unreported.
    /// </param>
    /// <param name="ordering">
    /// The nodes with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every node was ordered; <c>false</c> when a cycle left some unordered.</returns>
    public static bool TrySort<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(
        IEnumerable<TNode> nodes, out List<TNode> ordering)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => Sort<TNode, TTopology, TChildren, TOrder, TOrderedChildren,
            QueueReadyFrontier<TNode, DataStructures.Queue.Queue<TNode>>>(
            nodes, new(new DataStructures.Queue.Queue<TNode>()), out ordering);

    /// <summary>
    /// Orders the nodes so each precedes all of its children, taking the next node from the ready ones in the
    /// frontier's release discipline.
    /// </summary>
    /// <param name="nodes">
    /// Every node of the graph, not only its sources; a repeat counts once, and a node left out can go
    /// missing from <paramref name="ordering"/> unreported.
    /// </param>
    /// <param name="frontier">
    /// An empty frontier whose discipline picks which ready node is ordered next, and so which topological
    /// order comes out.
    /// </param>
    /// <param name="ordering">
    /// The nodes with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every node was ordered; <c>false</c> when a cycle left some unordered.</returns>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds nodes.</exception>
    public static bool TrySort<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TFrontier>(
        IEnumerable<TNode> nodes, TFrontier frontier, out List<TNode> ordering)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TFrontier : struct, IReadyFrontier<TNode>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException("The frontier must start empty.", nameof(frontier));
        }

        return Sort<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TFrontier>(nodes, frontier, out ordering);
    }

    // In the topology's own child order.
    /// <summary>
    /// Orders the nodes so each precedes all of its children, releasing each node's children in the
    /// topology's own order.
    /// </summary>
    /// <param name="nodes">
    /// Every node of the graph, not only its sources; a repeat counts once, and a node left out can go
    /// missing from <paramref name="ordering"/> unreported.
    /// </param>
    /// <param name="ordering">
    /// The nodes with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every node was ordered; <c>false</c> when a cycle left some unordered.</returns>
    public static bool TrySort<TNode, TTopology, TChildren>(
        IEnumerable<TNode> nodes, out List<TNode> ordering)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => TrySort<TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(nodes, out ordering);

    /// <summary>
    /// Orders the vertices so each precedes all of its children, releasing each vertex's children in
    /// <c>TOrder</c>'s order.
    /// </summary>
    /// <param name="vertices">Every vertex of the graph, as its own universe; a node left out can go missing unreported.</param>
    /// <param name="ordering">
    /// The vertices with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every vertex was ordered; <c>false</c> when a cycle left some unordered.</returns>
    public static bool TrySort<TVertices, TNode, TTopology, TChildren, TOrder, TOrderedChildren>(
        TVertices vertices, out List<TNode> ordering)
        where TVertices : struct, IVertices<TNode>
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        => TrySort<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(Enumerate<TNode, TVertices>(vertices), out ordering);

    // In the topology's own child order.
    /// <summary>
    /// Orders the vertices so each precedes all of its children, releasing each vertex's children in
    /// the topology's own order.
    /// </summary>
    /// <param name="vertices">Every vertex of the graph, as its own universe; a node left out can go missing unreported.</param>
    /// <param name="ordering">
    /// The vertices with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every vertex was ordered; <c>false</c> when a cycle left some unordered.</returns>
    public static bool TrySort<TVertices, TNode, TTopology, TChildren>(TVertices vertices, out List<TNode> ordering)
        where TVertices : struct, IVertices<TNode>
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => TrySort<TVertices, TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren>(
            vertices, out ordering);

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

    private static bool Sort<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TFrontier>(
        IEnumerable<TNode> nodes, TFrontier frontier, out List<TNode> ordering)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TFrontier : struct, IReadyFrontier<TNode>
    {
        // Distinct() guards more than a frontier double-release: without it, a repeated
        // input node inflates every child's in-degree once per occurrence in the pass
        // below, and the same repeated node then drains that inflation back out via one
        // decrement per occurrence during the walk - producing a silently duplicated
        // ordering, not a caught failure.
        var vertices = nodes.Distinct().ToList();
        var inDegree = BuildInDegree<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(vertices);

        foreach (var vertex in vertices)
        {
            if (inDegree[vertex] == 0)
            {
                frontier.Release(vertex);
            }
        }

        var sorted = new List<TNode>(vertices.Count);

        while (frontier.TryTakeNext(out var node))
        {
            sorted.Add(node);

            ReleaseChildren<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TFrontier>(node, inDegree, frontier);
        }

        ordering = sorted;
        return sorted.Count == vertices.Count;
    }

    private static Dictionary<TNode, int> BuildInDegree<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(
        List<TNode> vertices)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
    {
        var inDegree = new Dictionary<TNode, int>();

        foreach (var vertex in vertices)
        {
            inDegree.TryAdd(vertex, 0);

            var children = TOrder.Apply(TTopology.GetChildren(vertex));
            for (var i = 0; i < children.Count; i++)
            {
                var child = children.Get(i);
                inDegree[child] = inDegree.GetValueOrDefault(child) + 1;
            }
        }

        return inDegree;
    }

    // GetValueOrDefault, not the raw indexer: a child reachable only through a vertex
    // the caller omitted from `nodes` never got a dictionary entry from BuildInDegree,
    // and this still has to degrade to an incomplete result rather than throw - the
    // same "wrong answer, never an exception" shape every other unenforced precondition
    // in this repo has.
    private static void ReleaseChildren<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TFrontier>(
        TNode node, Dictionary<TNode, int> inDegree, TFrontier frontier)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TFrontier : struct, IReadyFrontier<TNode>
    {
        var children = TOrder.Apply(TTopology.GetChildren(node));
        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);
            var remaining = inDegree.GetValueOrDefault(child) - 1;
            inDegree[child] = remaining;

            if (remaining == 0)
            {
                frontier.Release(child);
            }
        }
    }
}
