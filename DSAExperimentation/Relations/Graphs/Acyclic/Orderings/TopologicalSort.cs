using DSAExperimentation.Products.Sequences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// Kahn's algorithm: repeatedly peel off nodes with no remaining incoming edges. Only
// the graph tier is required, not the DAG tier's acyclicity promise, because the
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
// vertex's true in-degree before the first node is ever dequeued. Only successors are
// read - IPredecessors is a capability of its own this sort does not ask for - so nothing
// here could discover a missing ancestor - this precondition is unenforced, the same shape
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
//
// One body over the successor chain (ARCHITECTURE.md §3.2): the adjacency arrives as a TSuccessors
// value, so a graph whose vertices are values is sorted by the same code, and the static overloads
// hand it default(StaticGraphSuccessors<...>).
/// <summary>Orders a graph's nodes so each precedes its children, or reports that a cycle prevents it.</summary>
public static class TopologicalSort
{
    // A graph has a cycle exactly when it has no such order, so nothing looks for a cycle in a way of its own.
    /// <summary>Says whether some edges lead back to where they began.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Each edge's source and target.</param>
    /// <returns>True when the graph has a cycle, an edge from a vertex to itself among them.</returns>
    public static bool HasCycle(int vertexCount, IReadOnlyList<(int From, int To)> edges) =>
        !TrySort<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren>(CompressedSuccessors.Of(vertexCount, edges), new(vertexCount), out _);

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
        => Sort<TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
            QueueReadyFrontier<TNode, Products.Sequences.Deques.Queues.Queue<TNode>>, HashVertexMap<TNode, int>>(
            default, nodes, new(new Products.Sequences.Deques.Queues.Queue<TNode>()), new HashVertexMap<TNode, int>(), out ordering);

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
        EmptyStart.Require(frontier.Count, nameof(frontier));

        return Sort<
            TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren, TFrontier,
            HashVertexMap<TNode, int>>(default, nodes, frontier, new HashVertexMap<TNode, int>(), out ordering);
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
        => TrySort<TNode, TTopology, TChildren, TOrder, TOrderedChildren>(VertexEnumeration.Of<TNode, TVertices>(vertices), out ordering);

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

    // The in-degree counts in a caller-supplied property map: over a dense universe a DenseVertexMap
    // keeps one count per vertex in an array, so the sort hashes nothing.
    /// <summary>
    /// Orders the vertices so each precedes all of its children, keeping the in-degree counts in a
    /// caller-supplied vertex map and releasing nodes first-ready, first-out.
    /// </summary>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <param name="inDegree">A map with no value set, which the sort fills with in-degree counts and drains.</param>
    /// <param name="ordering">
    /// The vertices with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every vertex was ordered; <c>false</c> when a cycle left some unordered.</returns>
    public static bool TrySort<TVertices, TNode, TTopology, TChildren, TInDegree>(
        TVertices vertices, TInDegree inDegree, out List<TNode> ordering)
        where TVertices : struct, IVertices<TNode>
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TInDegree : struct, IVertexMap<TNode, int>
        => Sort<
            TNode, StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, NaturalChildOrder<TNode, TChildren>,
            TChildren, QueueReadyFrontier<TNode, Products.Sequences.Deques.Queues.Queue<TNode>>, TInDegree>(
            default, VertexEnumeration.Of<TNode, TVertices>(vertices), new(new Products.Sequences.Deques.Queues.Queue<TNode>()), inDegree, out ordering);

    /// <summary>
    /// Orders a graph's universe so each vertex precedes all of its children, releasing each vertex's children
    /// in <c>TOrder</c>'s order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <param name="ordering">
    /// The vertices with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every vertex was ordered; <c>false</c> when a cycle left some unordered.</returns>
    public static bool TrySort<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren>(
        TSuccessors successors, TVertices vertices, out List<TVertex> ordering)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        => Sort<TVertex, TSuccessors, TChildren, TOrder, TOrderedChildren,
            QueueReadyFrontier<TVertex, Products.Sequences.Deques.Queues.Queue<TVertex>>, HashVertexMap<TVertex, int>>(
            successors, VertexEnumeration.Of<TVertex, TVertices>(vertices), new(new Products.Sequences.Deques.Queues.Queue<TVertex>()),
            new HashVertexMap<TVertex, int>(), out ordering);

    // In the topology's own child order.
    /// <summary>
    /// Orders a graph's universe so each vertex precedes all of its children, releasing each vertex's children
    /// in the topology's own order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <param name="ordering">
    /// The vertices with each before all of its children; when the sort fails, only those no cycle blocked.
    /// </param>
    /// <returns><c>true</c> when every vertex was ordered; <c>false</c> when a cycle left some unordered.</returns>
    public static bool TrySort<TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices, out List<TVertex> ordering)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => TrySort<TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren>(
            successors, vertices, out ordering);

    // The workspace form over the successor chain (round 9, I2; the ledger's G5, option (a)): the ready
    // frontier and the in-degree map are the caller's, so a caller sorting many graphs on one universe
    // allocates them once, and a stamped map resets in O(1) between runs. ARCHITECTURE.md's workspace rule
    // applies: both start empty, and a frontier holding nodes is refused; on return the frontier is empty
    // again - after a refused cycle too - and the map holds each vertex's in-degree left unconsumed (zero
    // for every ordered vertex), until the caller clears it; after a run that throws, both are
    // unspecified until cleared.
    /// <summary>
    /// Orders a graph's universe topologically by Kahn's algorithm, releasing ready vertices through a
    /// caller-supplied frontier and counting in-degrees in a caller-supplied property map, in the topology's own
    /// child order.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe.</param>
    /// <param name="frontier">An empty ready frontier, whose release discipline picks the order; it ends empty.</param>
    /// <param name="inDegree">A map with no value set, which the sort fills with in-degrees and consumes.</param>
    /// <param name="ordering">The vertices in topological order, or as many as precede a cycle.</param>
    /// <returns>True when every vertex was ordered; false when a cycle blocked some.</returns>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds vertices.</exception>
    public static bool TrySort<TSuccessors, TVertices, TVertex, TChildren, TFrontier, TInDegree>(
        TSuccessors successors, TVertices vertices, TFrontier frontier, TInDegree inDegree, out List<TVertex> ordering)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TFrontier : struct, IReadyFrontier<TVertex>
        where TInDegree : struct, IVertexMap<TVertex, int>
    {
        EmptyStart.Require(frontier.Count, nameof(frontier));

        return Sort<TVertex, TSuccessors, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren, TFrontier, TInDegree>(
            successors, VertexEnumeration.Of<TVertex, TVertices>(vertices), frontier, inDegree, out ordering);
    }

    // The in-degree counts are a vertex property map (TInDegree): hashed for the node-list overloads, any
    // map the caller supplies for the universe one. An unset vertex reads as in-degree 0, which is what
    // lets a child reached only through an omitted vertex degrade to an incomplete result, not throw.
    private static bool Sort<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TFrontier, TInDegree>(
        TSuccessors successors, IEnumerable<TNode> nodes, TFrontier frontier, TInDegree inDegree, out List<TNode> ordering)
        where TNode : notnull
        where TSuccessors : struct, ISuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TFrontier : struct, IReadyFrontier<TNode>
        where TInDegree : struct, IVertexMap<TNode, int>
    {
        // Distinct() guards more than a frontier double-release: without it, a repeated
        // input node inflates every child's in-degree once per occurrence in the pass
        // below, and the same repeated node then drains that inflation back out via one
        // decrement per occurrence during the walk - producing a silently duplicated
        // ordering, not a caught failure.
        var vertices = nodes.Distinct().ToList();
        BuildInDegree<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TInDegree>(successors, vertices, inDegree);

        foreach (var vertex in vertices)
        {
            if (inDegree.TryGetValue(vertex, out var degree) && degree == 0)
            {
                frontier.Release(vertex);
            }
        }

        var sorted = new List<TNode>(vertices.Count);

        while (frontier.TryTakeNext(out var node))
        {
            sorted.Add(node);

            ReleaseChildren<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TFrontier, TInDegree>(
                successors, node, inDegree, frontier);
        }

        ordering = sorted;
        return sorted.Count == vertices.Count;
    }

    private static void BuildInDegree<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TInDegree>(
        TSuccessors successors, List<TNode> vertices, TInDegree inDegree)
        where TNode : notnull
        where TSuccessors : struct, ISuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TInDegree : struct, IVertexMap<TNode, int>
    {
        foreach (var vertex in vertices)
        {
            if (!inDegree.TryGetValue(vertex, out _))
            {
                inDegree.Set(vertex, 0);
            }

            var children = TOrder.Apply(successors.Successors(vertex));
            for (var i = 0; i < children.Count; i++)
            {
                var child = children.Get(i);
                _ = inDegree.TryGetValue(child, out var count);
                inDegree.Set(child, count + 1);
            }
        }
    }

    // An unset count reads as 0, not an error: a child reachable only through a vertex
    // the caller omitted from `nodes` never got an entry from BuildInDegree,
    // and this still has to degrade to an incomplete result rather than throw - the
    // same "wrong answer, never an exception" shape every other unenforced precondition
    // in this repo has.
    private static void ReleaseChildren<TNode, TSuccessors, TChildren, TOrder, TOrderedChildren, TFrontier, TInDegree>(
        TSuccessors successors, TNode node, TInDegree inDegree, TFrontier frontier)
        where TNode : notnull
        where TSuccessors : struct, ISuccessors<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TFrontier : struct, IReadyFrontier<TNode>
        where TInDegree : struct, IVertexMap<TNode, int>
    {
        var children = TOrder.Apply(successors.Successors(node));
        for (var i = 0; i < children.Count; i++)
        {
            var child = children.Get(i);
            _ = inDegree.TryGetValue(child, out var count);
            var remaining = count - 1;
            inDegree.Set(child, remaining);

            if (remaining == 0)
            {
                frontier.Release(child);
            }
        }
    }
}
