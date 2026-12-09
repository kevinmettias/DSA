using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Algorithms.Graphs.MinimumSpanningTrees;

// Folder/namespace is plural (MinimumSpanningTrees) while the class stays singular
// (MinimumSpanningTree) - the same split ShortestPaths/ShortestPath already uses,
// and for the same reason: a bare same-named reference from a namespace segment
// with the identical name has no type-argument list to disambiguate it (§10.3),
// unlike KeyedDisjointSet<TKey>'s own arity-based escape.
//
// Reuses ShortestPath's own IEdges contract rather than inventing a new one - both are
// Graph-domain algorithms over the same "weighted edge out of a node" shape, so this is the
// same-domain reuse ARCHITECTURE.md §5 step 5 endorses, not the cross-domain borrowing it forbids.
//
// The edges arrive as a TWeighted value, the instance shape of IEdgeTopology, so a weighted
// topology that carries its context reaches the same body; the static overloads hand it
// default(StaticWeightedSuccessors<...>). The vertex is TVertex : notnull, so a value vertex is
// a KeyedDisjointSet key by EqualityComparer<TVertex>.Default, with no box and no map entry of
// the algorithm's own.
//
// TWeight is only IComparable<TWeight>, not INumber<TWeight> like ShortestPath -
// Kruskal sorts edges by weight but never adds them, so this is the weaker,
// sufficient constraint (the same reasoning behind BinarySearch's default
// IComparable<T> overload). Any INumber type already satisfies IComparable, so
// ShortestPath's own weighted-graph test fixtures work here unmodified.
//
// IEdges is per-node/directed - built for Dijkstra/A*'s single-direction
// relaxation - so a caller storing an undirected graph as symmetric adjacency will
// have each edge discovered twice, once from each endpoint. That only doubles the
// candidate list; it never changes which forest comes out, since the second
// discovery is always rejected by the IsConnected check below - the same
// "changes cost, not output" distinction DisjointSet's own linking policy relies on.
//
// A disconnected input graph is not an error: the scan below naturally produces a
// minimum spanning forest (one tree per connected component) rather than a single
// tree, which is Kruskal's well-known behavior, not a case this needs to guard
// against.
//
// Composes DataStructures.Graphs.Dags.Trees.Forests.KeyedDisjointSet<TKey>, which wraps this
// repo's dense-int-indexed DisjointSet with a key-assignment layer (its own doc
// comment explains the naming/placement). TryUnion's bool result covers a
// discovered edge whose neighbor falls outside the given vertices set (an
// incomplete-vertices precondition violation on the caller's part) - it's simply
// excluded rather than thrown on, the same "unchecked precondition" treatment
// BinarySearch's sortedness gets.
/// <summary>Kruskal's minimum spanning tree, a forest when the graph is disconnected.</summary>
public static class MinimumSpanningTree
{
    private const string UniverseMismatchMessage = "The disjoint sets must cover exactly the universe's indices.";


    /// <summary>Finds a minimum spanning forest of the vertices, one tree per connected component.</summary>
    /// <param name="vertices">Every vertex of the graph; an edge reaching a vertex outside them is left out.</param>
    /// <returns>The forest's edges, each as its two ends and its weight.</returns>
    public static List<(TNode A, TNode B, TWeight Weight)> Kruskal<TNode, TTopology, TEdges, TWeight>(
        IEnumerable<TNode> vertices)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : IComparable<TWeight>
        => KruskalCore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight>(
            default, vertices);

    /// <summary>Finds a minimum spanning forest of a graph's universe, one tree per connected component.</summary>
    /// <param name="vertices">Every vertex of the graph, as its own universe; an edge reaching a vertex outside it is left out.</param>
    /// <returns>The forest's edges, each as its two ends and its weight.</returns>
    public static List<(TNode A, TNode B, TWeight Weight)> Kruskal<TVertices, TNode, TTopology, TEdges, TWeight>(
        TVertices vertices)
        where TVertices : struct, IVertices<TNode>
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : IComparable<TWeight>
        => Kruskal<StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TVertices, TNode, TEdges, TWeight>(
            default, vertices);

    /// <summary>Finds a minimum spanning forest of a graph's universe, given the weighted adjacency.</summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe; an edge reaching a vertex outside it is left out.</param>
    /// <returns>The forest's edges, each as its two ends and its weight.</returns>
    public static List<(TVertex A, TVertex B, TWeight Weight)> Kruskal<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        => KruskalCore<TWeighted, TVertex, TEdges, TWeight>(weighted, Enumerate<TVertex, TVertices>(vertices));

    // Kruskal over a dense universe: the components are the array DisjointSet indexed by each vertex's own
    // universe index, where the general form keys a KeyedDisjointSet by the vertex and hashes every
    // lookup. Same candidate edges in the same sorted order, so the same forest; a separate name because
    // the IVertices universe overload already takes these arguments and keeps its weaker requirement.
    /// <summary>
    /// Finds a minimum spanning forest by Kruskal'''s algorithm over a dense universe, tracking components in an
    /// index-keyed disjoint set.
    /// </summary>
    /// <param name="weighted">The graph'''s weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex'''s identity.</param>
    /// <returns>The forest'''s edges, in the order Kruskal accepts them.</returns>
    public static List<(TVertex A, TVertex B, TWeight Weight)> KruskalDense<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        => KruskalDense<TWeighted, TVertices, TVertex, TEdges, TWeight, DisjointSet>(weighted, vertices, new DisjointSet(vertices.Count));

    // Kruskal over a dense universe with its components a strategy (program S): any IDisjointSets the caller
    // makes empty over the universe's indices - the hard-coded DisjointSet the overload above passes, the
    // union-find forest under any policies, quick-find or the reachability partition - so the partition
    // structure inside a real algorithm is a measured surface. Every implementation accepts the same edges in the
    // same order, since only the partition's answers decide.
    /// <summary>
    /// Finds a minimum spanning forest by Kruskal's algorithm over a dense universe, tracking components in the
    /// caller's disjoint sets.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <param name="components">Disjoint sets over the universe's indices, every index in a set of its own.</param>
    /// <returns>The forest's edges, in the order Kruskal accepts them.</returns>
    /// <exception cref="ArgumentException">The disjoint sets do not cover exactly the universe.</exception>
    public static List<(TVertex A, TVertex B, TWeight Weight)> KruskalDense<TWeighted, TVertices, TVertex, TEdges, TWeight, TSets>(
        TWeighted weighted, TVertices vertices, TSets components)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        where TSets : IDisjointSets
    {
        if (components.Count != vertices.Count)
        {
            throw new ArgumentException(UniverseMismatchMessage, nameof(components));
        }

        var candidates = CollectEdges<TWeighted, TVertex, TEdges, TWeight>(weighted, [.. Enumerate<TVertex, TVertices>(vertices)]);
        candidates.Sort((left, right) => left.Weight.CompareTo(right.Weight));

        var spanningEdges = new List<(TVertex A, TVertex B, TWeight Weight)>();

        foreach (var edge in candidates)
        {
            var (a, b) = (vertices.IndexOf(edge.A), vertices.IndexOf(edge.B));

            if (!components.IsConnected(a, b))
            {
                components.Union(a, b);
                spanningEdges.Add(edge);
            }
        }

        return spanningEdges;
    }

    private static List<(TVertex A, TVertex B, TWeight Weight)> KruskalCore<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, IEnumerable<TVertex> vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
    {
        var vertexList = vertices.ToList();
        var candidates = CollectEdges<TWeighted, TVertex, TEdges, TWeight>(weighted, vertexList);
        candidates.Sort((left, right) => left.Weight.CompareTo(right.Weight));

        var components = new KeyedDisjointSet<TVertex>(vertexList);
        var spanningEdges = new List<(TVertex A, TVertex B, TWeight Weight)>();

        foreach (var edge in candidates)
        {
            if (components.IsConnected(edge.A, edge.B))
            {
                continue;
            }

            if (components.TryUnion(edge.A, edge.B))
            {
                spanningEdges.Add(edge);
            }
        }

        return spanningEdges;
    }

    private static List<(TVertex A, TVertex B, TWeight Weight)> CollectEdges<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, List<TVertex> vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
    {
        var edges = new List<(TVertex A, TVertex B, TWeight Weight)>();

        foreach (var vertex in vertices)
        {
            var neighbors = weighted.Successors(vertex);

            for (var i = 0; i < neighbors.Count; i++)
            {
                var (weight, neighbor) = neighbors.Get(i);
                edges.Add((vertex, neighbor, weight));
            }
        }

        return edges;
    }

    // Prim's algorithm, the alternative strategy to Kruskal: grow each tree from a root, always taking the
    // cheapest edge that leaves it. The frontier is an IndexedHeap keyed by the universe's dense index,
    // holding each outside vertex once at its cheapest known connecting edge and lowering it in place
    // when a cheaper one appears, so the heap never exceeds the vertex count - O(E log V) - where Kruskal
    // sorts every edge. A disconnected graph yields a spanning forest, one tree per component, as
    // Kruskal's does; like Kruskal it expects an undirected graph stored as symmetric adjacency. Ties
    // may choose different edges from Kruskal's, but the total weight is the same. The frontier is a
    // dimension of its own (program S, S7): the second form takes any empty IIndexedPriorityQueue keyed by
    // the universe's index, and this one is that form closed over a fresh IndexedHeap, as it always was.
    /// <summary>
    /// Finds a minimum spanning forest by Prim's algorithm over a dense universe, growing each tree by its
    /// cheapest outgoing edge.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <returns>The forest's edges, each as (the vertex already in the tree, the vertex it joined, the edge's weight).</returns>
    public static List<(TVertex A, TVertex B, TWeight Weight)> Prim<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        => Prim<TWeighted, TVertices, TVertex, TEdges, TWeight, IndexedHeap<TWeight, MinHeapOrder<TWeight>>>(
            weighted, vertices, new IndexedHeap<TWeight, MinHeapOrder<TWeight>>(vertices.Count));

    /// <summary>
    /// Finds a minimum spanning forest by Prim's algorithm over a dense universe, growing each tree by its
    /// cheapest outgoing edge drawn from a caller-supplied indexed priority queue.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, symmetric for an undirected graph.</param>
    /// <param name="vertices">Every vertex, as a universe whose index is each vertex's identity.</param>
    /// <param name="frontier">
    /// An empty queue that accepts every index of the universe as a key, which the search fills and leaves empty.
    /// </param>
    /// <returns>The forest's edges, each as (the vertex already in the tree, the vertex it joined, the edge's weight).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="frontier"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> holds keys.</exception>
    public static List<(TVertex A, TVertex B, TWeight Weight)> Prim<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertices vertices, TFrontier frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>
    {
        ArgumentNullException.ThrowIfNull(frontier);

        QueueWorkspace.RequireEmptyFrontier(frontier.Count, nameof(frontier));

        var state = new PrimState<TVertex, TWeight, TFrontier>(frontier, new bool[vertices.Count], new int[vertices.Count], []);

        for (var root = 0; root < vertices.Count; root++)
        {
            if (!state.InTree[root])
            {
                Grow<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(weighted, vertices, root, state);
            }
        }

        return state.Edges;
    }

    // Grows one tree from a root not yet in any: the root joins, then the cheapest edge leaving the tree, again
    // and again, until no edge leaves it - one component's spanning tree.
    private static void Grow<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertices vertices, int root, PrimState<TVertex, TWeight, TFrontier> state)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>
    {
        state.InTree[root] = true;
        Relax<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(weighted, vertices, root, state);

        while (state.Frontier.TryPop(out var joined, out var weight))
        {
            state.InTree[joined] = true;
            state.Edges.Add((vertices.VertexAt(state.JoinedFrom[joined]), vertices.VertexAt(joined), weight));
            Relax<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(weighted, vertices, joined, state);
        }
    }

    // Offers every edge leaving a newly joined vertex to the frontier: a vertex outside the tree enters at
    // the edge's weight, or is lowered to it when the edge is cheaper than its current best.
    private static void Relax<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertices vertices, int from, PrimState<TVertex, TWeight, TFrontier> state)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : IComparable<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>
    {
        var edges = weighted.Successors(vertices.VertexAt(from));

        for (var i = 0; i < edges.Count; i++)
        {
            var (weight, neighbor) = edges.Get(i);
            var to = vertices.IndexOf(neighbor);

            if (!state.InTree[to])
            {
                Offer(state, to, weight, from);
            }
        }
    }

    // A vertex outside the tree enters the frontier at the edge's weight, or is lowered to it when the edge is
    // cheaper than its current best; either way the edge's tree end becomes the vertex it would join from.
    private static void Offer<TVertex, TWeight, TFrontier>(PrimState<TVertex, TWeight, TFrontier> state, int to, TWeight weight, int from)
        where TVertex : notnull
        where TWeight : IComparable<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>
    {
        if (!state.Frontier.Contains(to))
        {
            state.Frontier.Push(to, weight);
            state.JoinedFrom[to] = from;
        }
        else if (weight.CompareTo(state.Frontier.PriorityOf(to)) < 0)
        {
            state.Frontier.Update(to, weight);
            state.JoinedFrom[to] = from;
        }
    }

    // The search's state - the frontier, which vertices are in a tree, where each would join from, and the
    // edges taken - bundled so a step names one parameter.
    private readonly record struct PrimState<TVertex, TWeight, TFrontier>(
        TFrontier Frontier, bool[] InTree, int[] JoinedFrom, List<(TVertex A, TVertex B, TWeight Weight)> Edges)
        where TVertex : notnull
        where TWeight : IComparable<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>;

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
}
